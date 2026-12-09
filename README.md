# TravelPlaces11 – Места за посещение

Учебен проект по Интернет програмиране с ASP.NET Core MVC, Entity Framework Core и SQL Server. Приложението съхранява туристически обекти: име, област, вид, входна такса и описание. Входната такса не може да е отрицателна.

## Функционалност

- Списък с туристически обекти със средна оценка от отзивите.
- Търсене по име.
- Филтриране по вид.
- Добавяне на обект с валидация (името, областта и видът са задължителни, таксата е ≥ 0).
- Проверка за дублиране: не може да се добави място със същото име в същата област.
- Страница с детайли и отзиви за всеки обект.
- Добавяне на отзив (оценка от 1 до 5, коментар, дата на посещение).
- Защита на формулярите срещу CSRF (antiforgery token).
- Демо данни при стартиране в режим Development.

## Ентитита

| Ентити | Описание |
| --- | --- |
| `Area` | Област (28-те области на България). |
| `PlaceType` | Вид обект: музей, крепост, манастир и др. |
| `TravelPlace` | Туристически обект: име, област, вид, такса, описание. |
| `Visitor` | Посетител: име и имейл (уникален). |
| `Review` | Отзив на посетител за обект: оценка, коментар, дата. |

Връзки:

- Една `Area` има много `TravelPlace`.
- Един `PlaceType` има много `TravelPlace`.
- `TravelPlace` и `Visitor` са свързани „много към много“ чрез `Review`.

Ограничения в базата: `Fee >= 0` и `Rating` между 1 и 5 (check constraints), уникални имена на области и видове, уникален имейл на посетител.

## Архитектура

| Проект | Зависи от | Предназначение |
| --- | --- | --- |
| `TravelPlaces11.Web` | Services, Data | Контролери, ViewModel-и, Razor изгледи, валидационни атрибути и AutoMapper профил. |
| `TravelPlaces11.Services` | Data | `PlaceService` и `LookupService`, DTO-та. |
| `TravelPLaces11.Data` | — | Ентитита, `TravelPlaces11DbContext`, миграции, демо данни. |

Правило: ентититата са в `Data`, DTO-тата са в `Services`, а ViewModel-ите са в `Web`. `Services` не зависи от `Web` и не приема неговите ViewModel-и.

### Поток на данните

```
Браузър → PlaceController → IPlaceService → DbContext → SQL Server
Резултат: ентити → DTO → ViewModel → Razor View → HTML
```

## DTO и ViewModel

Ентитите, DTO и ViewModel са отделни класове. Те не са нови таблици и не изискват миграция.

| Слой | Клас | Предназначение |
| --- | --- | --- |
| Services | `PlaceListDto` | Данни за списъка: име, област, вид, такса, оценка, брой отзиви. |
| Services | `PlaceDetailsDto`, `ReviewDto` | Данни за страницата с детайли и отзивите. |
| Services | `CreatePlaceDto`, `CreateReviewDto` | Вход към сервиза при добавяне. |
| Services | `LookupDto` | Елементи за падащите списъци (области, видове). |
| Web | `PlacesIndexViewModel` | Списък, търсене и филтър за страницата. |
| Web | `PlaceDetailsViewModel` | Детайли на мястото и формата за нов отзив. |
| Web | `CreatePlaceViewModel` | Форма за ново място с правила за валидация. |
| Web | `CreateReviewViewModel` | Форма за нов отзив с правила за валидация. |

## Валидация

- **Стандартни атрибути:** `Required`, `StringLength`, `Range`, `EmailAddress`, `Display` във ViewModel-ите.
- **Собствени атрибути** (папка `Validations`):
  - `NotFutureDate` – датата на посещение не може да е преди зададена година и не може да е в бъдещето.
  - `MaxDecimalPlaces` – входната такса може да има най-много 2 цифри след десетичната точка.
- **Проверка чрез сервиза:** `PlaceExistsAsync` проверява в базата дали вече има място със същото име в същата област. Контролерът добавя грешка към полето „Име“ чрез `ModelState`.
- При невалиден вход се връща същият изглед със запазените данни и грешките. Записът не се извиква.
- Собствените атрибути работят само на сървъра, а сървърната проверка е задължителна.

## AutoMapper

- Пакетът е добавен в `TravelPlaces11.Web`.
- Профилът `WebProfile` (папка `Mappings`) описва съответствията `CreatePlaceViewModel` ↔ `CreatePlaceDto` и `CreateReviewViewModel` ↔ `CreateReviewDto`.
- Регистрацията е в `Program.cs` чрез `AddAutoMapper`, а `IMapper` се получава през конструктора на `PlaceController`.
- AutoMapper само преобразува данни. Той не валидира и не записва в базата.

## Защита от CSRF (antiforgery)

- В `Program.cs` е регистриран глобалният филтър `AutoValidateAntiforgeryTokenAttribute`. Той изисква token за всички POST заявки.
- Формите използват Form Tag Helper (`asp-controller`, `asp-action`), който добавя token автоматично.
- Заявка без token или с променен token получава HTTP 400 и не променя базата.

## Стартиране

1. Проверете connection string-а в `TravelPlaces11/appsettings.json`.
2. В Package Manager Console изпълнете `Update-Database -Project TravelPLaces11.Data -StartupProject TravelPlaces11.Web`.
3. Стартирайте `TravelPlaces11.Web`.