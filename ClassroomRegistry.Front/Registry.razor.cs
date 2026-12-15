using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Components;
using ClassroomRegistry.Domain;
using ClassroomRegistry.Domain.Contracts;

namespace ClassroomRegistry.Front;

public partial class Registry
{
    [Parameter] public string? Section { get; set; }
    [Parameter] public Guid? RoomId { get; set; }

    private List<ClassroomRow> rooms = [];
    private List<AssetRow> assets = [];
    private List<SoftwareRow> programs = [];
    private List<InstallationRow> installations = [];
    private ClassroomDetails? detail;
    private string buildingFilter = "";
    private IEnumerable<string> Buildings => rooms.Select(room => room.Building).Distinct(StringComparer.OrdinalIgnoreCase);
    private string search = "";
    private string? edit, editPath, confirm, confirmLabel, message;
    private bool loading, saving, failure;
    private ElementReference editor;
    private bool focusEditor;
    private string building = "", number = "", name = "", inventoryNumber = "", version = "", publisher = "";
    private int capacity;
    private Guid classroom, software;
    private AssetCategory category;
    private AssetCondition condition;
    private DateOnly installedOn;

    private string Kind => Section switch { "imushchestvo" => "assets", "programmy" => "software", "ustanovki" => "installations", _ => "classrooms" };
    private string Title => detail is not null ? $"Аудитория {detail.Room.Label}" : Kind switch
    {
        "assets" => "Имущество", "software" => "Программы", "installations" => "Установки ПО", _ => "Аудитории"
    };
    private long SeatCount => rooms.Sum(room => (long)room.Capacity);
    private static string Plural(long count, string one, string few, string many) =>
        count % 100 is >= 11 and <= 14 ? many : (count % 10) switch
        {
            1 => one,
            2 or 3 or 4 => few,
            _ => many
        };

    private string Description => Kind switch
    {
        "assets" => "Оборудование и мебель по инвентарным номерам.",
        "software" => "Каталог программ и версий для учебных занятий.",
        "installations" => "Версии программ, зарегистрированные в аудиториях.",
        _ => $"{rooms.Count} {Plural(rooms.Count, "аудитория", "аудитории", "аудиторий")} · " +
             $"{Buildings.Count()} {Plural(Buildings.Count(), "корпус", "корпуса", "корпусов")} · " +
             $"{SeatCount} {Plural(SeatCount, "учебное место", "учебных места", "учебных мест")}"
    };
    private string NewLabel => CreateLabel(Kind);
    private string EditorTitle => editPath is null ? CreateLabel(edit) : edit switch
    {
        "assets" => "Изменить имущество",
        "software" => "Изменить программу",
        "installations" => "Изменить дату установки",
        _ => "Изменить аудиторию"
    };
    private static string CreateLabel(string? kind) => kind switch { "assets" => "Добавить имущество", "software" => "Добавить программу", "installations" => "Добавить установку", _ => "Добавить аудиторию" };
    private string SearchLabel => Kind switch { "assets" => "Инвентарный номер или название", "software" => "Название или версия", "installations" => "Программа или аудитория", _ => "Поиск по номеру или названию" };
    private int Total => Kind switch { "assets" => assets.Count, "software" => programs.Count, "installations" => installations.Count, _ => rooms.Count };
    private int FilteredCount => Kind switch { "assets" => FilteredAssets.Count, "software" => FilteredPrograms.Count, "installations" => FilteredInstallations.Count, _ => FilteredRooms.Count };
    private List<ClassroomRow> FilteredRooms => rooms
        .Where(x => buildingFilter.Length == 0 || string.Equals(x.Building, buildingFilter, StringComparison.OrdinalIgnoreCase))
        .Where(x => Matches(x.Building, x.Number, x.Label, x.Name))
        .ToList();
    private List<AssetRow> FilteredAssets => assets.Where(x => Matches(x.Name, x.InventoryNumber, x.ClassroomLabel)).ToList();
    private List<SoftwareRow> FilteredPrograms => programs.Where(x => Matches(x.Name, x.Version, x.Publisher)).ToList();
    private List<InstallationRow> FilteredInstallations => installations.Where(x => Matches(x.SoftwareName, x.Version, x.ClassroomLabel)).ToList();

    protected override Task OnParametersSetAsync()
    {
        Cancel();
        search = buildingFilter = "";
        return Load();
    }

    private bool Matches(params string?[] values) =>
        string.IsNullOrWhiteSpace(search) || values.Any(value => value?.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase) == true);

    private async Task Load()
    {
        loading = true;
        detail = null;
        try
        {
            using var http = Clients.CreateClient("Registry");
            rooms = await Get<List<ClassroomRow>>(http, "classrooms");
            if (!Buildings.Contains(buildingFilter, StringComparer.OrdinalIgnoreCase))
                buildingFilter = "";
            if (RoomId is { } id)
            {
                detail = await Get<ClassroomDetails>(http, $"classrooms/{id}");
                programs = await Get<List<SoftwareRow>>(http, "software");
            }
            else
            {
                switch (Kind)
                {
                    case "assets": assets = await Get<List<AssetRow>>(http, "assets"); break;
                    case "software": programs = await Get<List<SoftwareRow>>(http, "software"); break;
                    case "installations":
                        programs = await Get<List<SoftwareRow>>(http, "software");
                        installations = await Get<List<InstallationRow>>(http, "installations");
                        break;
                }
            }
        }
        catch (HttpRequestException error)
        {
            Error(error.StatusCode == HttpStatusCode.NotFound ? "Аудитория больше не существует." : "Не удалось загрузить реестр. Обновите страницу.");
        }
        catch (TaskCanceledException) { Error("Сервер не ответил. Обновите страницу."); }
        finally { loading = false; }
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (focusEditor && (edit is not null || confirm is not null))
        {
            focusEditor = false;
            await editor.FocusAsync();
        }
    }

    private void Begin(string kind)
    {
        Cancel();
        focusEditor = true;
        edit = kind;
        building = number = name = inventoryNumber = version = publisher = "";
        if (kind == "classrooms") building = buildingFilter;
        capacity = 0;
        classroom = RoomId ?? rooms.FirstOrDefault()?.Id ?? Guid.Empty;
        software = programs.FirstOrDefault()?.Id ?? Guid.Empty;
        category = AssetCategory.Equipment;
        condition = AssetCondition.Serviceable;
        installedOn = DateOnly.FromDateTime(DateTime.Today);
    }

    private async Task EditRecord(string kind, string id)
    {
        if (saving) return;
        Begin(kind);
        edit = null;
        var path = $"{kind}/{id}";
        try
        {
            using var http = Clients.CreateClient("Registry");
            switch (kind)
            {
                case "classrooms":
                    var room = (await Get<ClassroomDetails>(http, path)).Room;
                    (building, number, name, capacity) = (room.Building, room.Number, room.Name ?? "", room.Capacity);
                    break;
                case "assets":
                    var asset = await Get<AssetRow>(http, path);
                    (classroom, inventoryNumber, name, category, condition) =
                        (asset.ClassroomId, asset.InventoryNumber, asset.Name, asset.Category, asset.Condition);
                    break;
                case "software":
                    var program = await Get<SoftwareRow>(http, path);
                    (name, version, publisher) = (program.Name, program.Version, program.Publisher ?? "");
                    break;
                case "installations":
                    var install = await Get<InstallationRow>(http, path);
                    (classroom, software, installedOn) = (install.ClassroomId, install.SoftwareId, install.InstalledOn);
                    break;
            }
            editPath = path;
            edit = kind;
        }
        catch (HttpRequestException) { Error("Не удалось открыть запись. Обновите реестр."); }
        catch (TaskCanceledException) { Error("Сервер не ответил. Повторите попытку."); }
    }

    private void AskDelete(string kind, string id, string label)
    {
        Cancel();
        focusEditor = true;
        confirm = $"{kind}/{id}";
        confirmLabel = label;
    }

    private Task Delete() => confirm is null ? Task.CompletedTask : Change(HttpMethod.Delete, confirm, null);

    private Task Save()
    {
        if (edit is null) return Task.CompletedTask;
        object data = edit switch
        {
            "classrooms" => new ClassroomInput(building, number, name, capacity),
            "assets" => new AssetInput(classroom, inventoryNumber, name, category, condition),
            "software" => new SoftwareInput(name, version, publisher),
            "installations" when editPath is not null => new InstallationDateInput(installedOn),
            _ => new InstallationInput(classroom, software, installedOn)
        };
        return Change(editPath is null ? HttpMethod.Post : HttpMethod.Put, editPath ?? edit, data);
    }

    private async Task Change(HttpMethod method, string path, object? data)
    {
        if (saving) return;
        saving = true;
        message = null;
        try
        {
            using var http = Clients.CreateClient("Registry");
            using var request = new HttpRequestMessage(method, $"api/{path}");
            if (data is not null) request.Content = JsonContent.Create(data, data.GetType());
            using var response = await http.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                var problem = await response.Content.ReadFromJsonAsync<ApiProblem>();
                Error(problem?.Status switch
                {
                    400 => "Проверьте обязательные поля, допустимые значения и длину текста.",
                    404 => "Запись не найдена. Обновите реестр.",
                    _ => problem?.Title ?? "Изменение не сохранено. Повторите попытку."
                });
                return;
            }

            Cancel();
            message = method == HttpMethod.Delete ? "Запись удалена." : "Изменения сохранены.";
            await Load();
        }
        catch (HttpRequestException) { Error("Не удалось связаться с сервером."); }
        catch (System.Text.Json.JsonException) { Error("Сервер не смог обработать запрос. Повторите попытку."); }
        catch (TaskCanceledException) { Error("Истекло время ожидания. Проверьте состояние записи перед повтором."); }
        finally { saving = false; }
    }

    private void Cancel()
    {
        focusEditor = false;
        edit = editPath = confirm = confirmLabel = message = null;
        failure = false;
    }

    private void Error(string text)
    {
        message = text;
        failure = true;
    }

    private static async Task<T> Get<T>(HttpClient http, string path) =>
        await http.GetFromJsonAsync<T>($"api/{path}") ?? throw new HttpRequestException("Пустой ответ.");

    private static string CategoryLabel(AssetCategory value) => value == AssetCategory.Furniture ? "Мебель" : "Оборудование";
    private static string ConditionLabel(AssetCondition value) => value switch
    {
        AssetCondition.NeedsRepair => "Требует ремонта", AssetCondition.Unusable => "Непригодно", _ => "Исправно"
    };
    private static string ConditionClass(AssetCondition value) => value switch
    {
        AssetCondition.NeedsRepair => "warning", AssetCondition.Unusable => "broken", _ => ""
    };
    private sealed record ApiProblem(string? Title, int? Status);
}
