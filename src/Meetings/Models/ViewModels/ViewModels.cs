using System.ComponentModel.DataAnnotations;
using Meetings.Data.Repositories;
using Microsoft.AspNetCore.Http;

namespace Meetings.Models.ViewModels;

public record ChipFilter(string? Current, string? Search, string Controller);

public class HomeViewModel
{
    public List<Community> Communities { get; set; } = new();
    public List<Meeting> Upcoming { get; set; } = new();
    public List<Meeting> LanternPosters { get; set; } = new();
    public List<Post> Highlights { get; set; } = new();
    public List<CultureArticle> Articles { get; set; } = new();
    public DailyFact? Fact { get; set; }
    public List<Tag> Tags { get; set; } = new();
}

public class CommunityCatalogViewModel
{
    public List<Community> Communities { get; set; } = new();
    public string? Category { get; set; }
    public string? Search { get; set; }
}

public class CommunityDetailsViewModel
{
    public Community Community { get; set; } = new();
    public List<CommunityImage> Images { get; set; } = new();
    public List<Meeting> Upcoming { get; set; } = new();
    public List<Post> Posts { get; set; } = new();
    public List<Community> Related { get; set; } = new();
    public bool CanAddPhotos { get; set; }
    public List<MeetingReview> Reviews { get; set; } = new();
    public List<MeetingPhoto> Memories { get; set; } = new();
}

public class MeetingCatalogViewModel
{
    public List<Meeting> Meetings { get; set; } = new();
    public string? Category { get; set; }
    public string? Search { get; set; }
}

public class MeetingDetailsViewModel
{
    public Meeting Meeting { get; set; } = new();
    public bool IsRegistered { get; set; }
    public bool IsFavorite { get; set; }
    public bool IsOwner { get; set; }
    public List<MeetingReview> Reviews { get; set; } = new();
    public List<MeetingPhoto> Photos { get; set; } = new();
    /// <summary>Отзыв и фото оставляют участники и организатор, когда встреча прошла.</summary>
    public bool CanShare { get; set; }
    public MeetingReview? MyReview { get; set; }
    public double? AverageRating => Reviews.Count == 0 ? null : Math.Round(Reviews.Average(r => r.Rating), 1);
}

public class SearchViewModel
{
    public string? Query { get; set; }
    public string? Country { get; set; }
    public List<Community> Communities { get; set; } = new();
    public List<Meeting> Meetings { get; set; } = new();
    public List<CultureArticle> Articles { get; set; } = new();
    public int Total => Communities.Count + Meetings.Count + Articles.Count;
}

public class CalendarViewModel
{
    public List<Meeting> Upcoming { get; set; } = new();
}

public class CultureIndexViewModel
{
    public List<CultureArticle> Articles { get; set; } = new();
    public string? Category { get; set; }
}

public class CultureDetailsViewModel
{
    public CultureArticle Article { get; set; } = new();
    public List<ArticleBlock> Blocks { get; set; } = new();
    public List<CultureArticle> Related { get; set; } = new();
}

public class ProfileViewModel
{
    public User User { get; set; } = new();
    public List<Meeting> Upcoming { get; set; } = new();
    public List<Meeting> History { get; set; } = new();
}

public class DashboardViewModel
{
    public int EventCount { get; set; }
    public int ParticipantCount { get; set; }
    public int PostCount { get; set; }
    public List<Meeting> Events { get; set; } = new();
    public List<Post> Posts { get; set; } = new();
}

public class ParticipantsViewModel
{
    public Meeting Meeting { get; set; } = new();
    public List<Registration> Participants { get; set; } = new();
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Введите имя пользователя.")]
    [StringLength(40, MinimumLength = 3, ErrorMessage = "Имя пользователя: от 3 до 40 символов.")]
    [RegularExpression(@"^[A-Za-z0-9_\-]+$", ErrorMessage = "Только латиница, цифры, _ и -.")]
    [Display(Name = "Username")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Введите email.")]
    [EmailAddress(ErrorMessage = "Похоже, это не email.")]
    [StringLength(256)]
    [Display(Name = "Email")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Введите пароль.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Пароль: не короче 8 символов.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Повторите пароль.")]
    [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm Password")]
    public string ConfirmPassword { get; set; } = "";

    [Required(ErrorMessage = "Выберите тип аккаунта.")]
    [RegularExpression("^(User|Organizer)$", ErrorMessage = "Выберите тип аккаунта.")]
    [Display(Name = "Account Type")]
    public string AccountType { get; set; } = Roles.User;
}

public class LoginViewModel
{
    [Required(ErrorMessage = "Введите username или email.")]
    [Display(Name = "Username или email")]
    public string Login { get; set; } = "";

    [Required(ErrorMessage = "Введите пароль.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = "";

    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public class ProfileEditViewModel
{
    [Required(ErrorMessage = "Введите имя пользователя.")]
    [StringLength(40, MinimumLength = 3, ErrorMessage = "Имя пользователя: от 3 до 40 символов.")]
    [RegularExpression(@"^[A-Za-z0-9_\-]+$", ErrorMessage = "Только латиница, цифры, _ и -.")]
    [Display(Name = "Username")]
    public string Username { get; set; } = "";

    [StringLength(500, ErrorMessage = "Не больше 500 символов.")]
    [Display(Name = "О себе")]
    public string? Bio { get; set; }

    [Display(Name = "Аватар")]
    public IFormFile? Avatar { get; set; }
    public string? CurrentAvatarUrl { get; set; }
}

public class MeetingFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Укажите название.")]
    [StringLength(160, MinimumLength = 3, ErrorMessage = "Название: от 3 до 160 символов.")]
    [Display(Name = "Название")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Добавьте описание.")]
    [StringLength(4000, MinimumLength = 10, ErrorMessage = "Описание: от 10 до 4000 символов.")]
    [Display(Name = "Описание")]
    public string Description { get; set; } = "";

    [Required(ErrorMessage = "Выберите категорию.")]
    [Display(Name = "Категория")]
    public string Category { get; set; } = "";

    [Required(ErrorMessage = "Выберите сообщество.")]
    [Range(1, int.MaxValue, ErrorMessage = "Выберите сообщество.")]
    [Display(Name = "Сообщество")]
    public int CommunityId { get; set; }

    [Required(ErrorMessage = "Укажите дату.")]
    [DataType(DataType.Date)]
    [Display(Name = "Дата")]
    public DateTime? Date { get; set; }

    [Required(ErrorMessage = "Укажите время.")]
    [DataType(DataType.Time)]
    [Display(Name = "Время")]
    public TimeSpan? Time { get; set; }

    [Required(ErrorMessage = "Укажите место.")]
    [StringLength(200, ErrorMessage = "Не больше 200 символов.")]
    [Display(Name = "Место проведения")]
    public string Location { get; set; } = "";

    [Display(Name = "Обложка")]
    public IFormFile? Cover { get; set; }
    public string? CurrentCoverUrl { get; set; }

    [StringLength(1000, ErrorMessage = "Не больше 1000 символов.")]
    [Display(Name = "Дополнительная информация")]
    public string? AdditionalInfo { get; set; }

    [Display(Name = "Теги")]
    public List<int> TagIds { get; set; } = new();

    [StringLength(200, ErrorMessage = "Не больше 200 символов.")]
    [Display(Name = "Новые теги через запятую")]
    public string? NewTags { get; set; }

    public List<Community> CommunityOptions { get; set; } = new();
    public List<Tag> TagOptions { get; set; } = new();
}

public class PostFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Укажите заголовок.")]
    [StringLength(160, MinimumLength = 3, ErrorMessage = "Заголовок: от 3 до 160 символов.")]
    [Display(Name = "Заголовок")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Напишите текст.")]
    [StringLength(8000, MinimumLength = 10, ErrorMessage = "Текст: от 10 до 8000 символов.")]
    [Display(Name = "Основной текст")]
    public string Content { get; set; } = "";

    [Display(Name = "Изображение")]
    public IFormFile? Image { get; set; }
    public string? CurrentImageUrl { get; set; }

    [Display(Name = "Сообщество")]
    public int? CommunityId { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Дата публикации")]
    public DateTime? PublishDate { get; set; }

    public List<Community> CommunityOptions { get; set; } = new();
}

public class FandomViewModel
{
    public string? Country { get; set; }
    public int? TagId { get; set; }
    public string? TagName { get; set; }
    public List<Tag> Tags { get; set; } = new();
    public List<Meeting> Meetings { get; set; } = new();
}

public class FavoritesViewModel
{
    public List<Meeting> Upcoming { get; set; } = new();
    public List<Meeting> Past { get; set; } = new();
}

/// <summary>Мероприятие для календаря личного кабинета: всё, что показывает карточка справа.</summary>
public record CabinetEvent(int Id, string Title, string Date, int Day, int Month, int Year, string Time, string Location,
    string Poster, string Description, string Color, string Url, bool Past, bool Favorite, bool Registered, List<string> Tags,
    string? TicketUrl, string IcsUrl, string MapUrl);

public class CabinetViewModel
{
    public User User { get; set; } = new();
    public List<CabinetEvent> Events { get; set; } = new();
    public List<string> Tags { get; set; } = new();
    public int UpcomingCount { get; set; }
    public int FavoriteCount { get; set; }
    public bool IsOrganizer { get; set; }
    public MeetingFormViewModel? Editor { get; set; }
    public List<Meeting> MyEvents { get; set; } = new();
}

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Введите текущий пароль.")]
    [DataType(DataType.Password)]
    [Display(Name = "Текущий пароль")]
    public string CurrentPassword { get; set; } = "";

    [Required(ErrorMessage = "Введите новый пароль.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Пароль: не короче 8 символов.")]
    [DataType(DataType.Password)]
    [Display(Name = "Новый пароль")]
    public string NewPassword { get; set; } = "";

    [Required(ErrorMessage = "Повторите новый пароль.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Пароли не совпадают.")]
    [DataType(DataType.Password)]
    [Display(Name = "Новый пароль ещё раз")]
    public string ConfirmPassword { get; set; } = "";
}

public class DeleteAccountViewModel
{
    [Required(ErrorMessage = "Введите пароль, чтобы подтвердить удаление.")]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; } = "";
}

public class SettingsViewModel
{
    public User User { get; set; } = new();
    public ChangePasswordViewModel Password { get; set; } = new();
    public DeleteAccountViewModel Delete { get; set; } = new();
    public bool HasRecoveryCode { get; set; }
    /// <summary>Только что созданный код: показывается один раз.</summary>
    public string? NewRecoveryCode { get; set; }
}

public class RecoverViewModel
{
    [Required(ErrorMessage = "Введите username или email.")]
    [Display(Name = "Username или email")]
    public string Login { get; set; } = "";

    [Required(ErrorMessage = "Введите код восстановления.")]
    [Display(Name = "Код восстановления")]
    public string Code { get; set; } = "";

    [Required(ErrorMessage = "Введите новый пароль.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Пароль: не короче 8 символов.")]
    [DataType(DataType.Password)]
    [Display(Name = "Новый пароль")]
    public string NewPassword { get; set; } = "";

    [Required(ErrorMessage = "Повторите новый пароль.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Пароли не совпадают.")]
    [DataType(DataType.Password)]
    [Display(Name = "Новый пароль ещё раз")]
    public string ConfirmPassword { get; set; } = "";
}

public class RestoreViewModel
{
    public string Username { get; set; } = "";
    public DateTime DeletedAt { get; set; }
    public DateTime RestoreUntil { get; set; }
}

// ---------- Админка ----------

public class AdminIndexViewModel
{
    public SiteStats Stats { get; set; } = new(0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
}

public class CommunityFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Укажите название.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "Название: от 3 до 120 символов.")]
    [Display(Name = "Название")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Выберите категорию.")]
    [Display(Name = "Категория")]
    public string Category { get; set; } = "";

    [Required(ErrorMessage = "Выберите страну.")]
    [Display(Name = "Страна")]
    public string Country { get; set; } = "";

    [Required(ErrorMessage = "Добавьте краткое описание.")]
    [StringLength(300, MinimumLength = 10, ErrorMessage = "Краткое описание: от 10 до 300 символов.")]
    [Display(Name = "Краткое описание")]
    public string ShortDescription { get; set; } = "";

    [Required(ErrorMessage = "Добавьте описание.")]
    [StringLength(6000, MinimumLength = 20, ErrorMessage = "Описание: от 20 до 6000 символов.")]
    [Display(Name = "Описание")]
    public string Description { get; set; } = "";

    [Display(Name = "Обложка")]
    public IFormFile? Cover { get; set; }
    public string? CurrentCoverUrl { get; set; }
}

public class ArticleFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Укажите заголовок.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Заголовок: от 3 до 200 символов.")]
    [Display(Name = "Заголовок")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Выберите рубрику.")]
    [Display(Name = "Рубрика")]
    public string Category { get; set; } = "";

    [Required(ErrorMessage = "Выберите страну.")]
    [Display(Name = "Страна")]
    public string Country { get; set; } = "";

    [Required(ErrorMessage = "Напишите текст статьи.")]
    [StringLength(30000, MinimumLength = 50, ErrorMessage = "Текст: от 50 до 30000 символов.")]
    [Display(Name = "Текст статьи")]
    public string Content { get; set; } = "";

    [Display(Name = "Обложка")]
    public IFormFile? Cover { get; set; }
    public string? CurrentCoverUrl { get; set; }
}

public class FactFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Укажите заголовок.")]
    [StringLength(160, MinimumLength = 3, ErrorMessage = "Заголовок: от 3 до 160 символов.")]
    [Display(Name = "Заголовок")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Напишите факт.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Текст: от 10 до 2000 символов.")]
    [Display(Name = "Текст факта")]
    public string Content { get; set; } = "";

    [Required(ErrorMessage = "Укажите тему.")]
    [StringLength(60, ErrorMessage = "Не больше 60 символов.")]
    [Display(Name = "Тема")]
    public string Category { get; set; } = "";

    [Display(Name = "Картинка")]
    public IFormFile? Image { get; set; }
    public string? CurrentImageUrl { get; set; }
}

public class AdminUsersViewModel
{
    public List<User> Users { get; set; } = new();
    public string? Search { get; set; }
}

public class ForgotPasswordViewModel
{
    [Required(ErrorMessage = "Введите email.")]
    [EmailAddress(ErrorMessage = "Похоже, в email опечатка.")]
    [Display(Name = "Email, указанный при регистрации")]
    public string Email { get; set; } = "";
}

public class ResetPasswordViewModel
{
    public int UserId { get; set; }
    public string Token { get; set; } = "";

    [Required(ErrorMessage = "Введите новый пароль.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Пароль: не короче 8 символов.")]
    [DataType(DataType.Password)]
    [Display(Name = "Новый пароль")]
    public string NewPassword { get; set; } = "";

    [Required(ErrorMessage = "Повторите новый пароль.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Пароли не совпадают.")]
    [DataType(DataType.Password)]
    [Display(Name = "Новый пароль ещё раз")]
    public string ConfirmPassword { get; set; } = "";
}

public class TicketViewModel
{
    public Meeting Meeting { get; set; } = new();
    public Registration Ticket { get; set; } = new();
    /// <summary>Ссылка в QR-коде: организатор сканирует её телефоном и отмечает гостя.</summary>
    public string CheckInUrl { get; set; } = "";
}

public class CheckInViewModel
{
    public string? Code { get; set; }
    public Registration? Ticket { get; set; }
    public Meeting? Meeting { get; set; }
    public string? Message { get; set; }
    public bool Success { get; set; }
}

public class AdminReportsViewModel
{
    public List<Report> Reports { get; set; } = new();
    public bool OpenOnly { get; set; }
}

public class AdminMeetingsViewModel
{
    public List<Meeting> Meetings { get; set; } = new();
    public List<Post> Posts { get; set; } = new();
    public string? Search { get; set; }
}
