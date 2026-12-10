# ВелосипедДрайв 

Учебное приложение: Windows Forms (C#, .NET Framework) + SQL Server.
Магазин велосипедов: товары, скидки, остатки, заказы; роли — гость, клиент, менеджер, администратор.

## Запуск
1. Откройте скрипт `BikeStoreBD.sql` в SSMS и выполните его — создастся БД с данными.
2. Откройте `BikeStore.sln` в Visual Studio 2019/2022.
3. При необходимости укажите свой сервер в строке подключения в файле `Db.cs`.
4. F5 — запуск. Фото товаров лежат в `Images\`, логотип и иконка — в `Resources\`.

## Учетные записи для проверки
| Роль | Логин | Пароль |
|---|---|---|
| Администратор | 5d4zbu@tutanota.com | rwVDh9 |
| Менеджер | 1qz4kw@mail.com | gynQMT |
| Клиент | 1diph5e@tutanota.com | 8ntwUp |
| Гость | кнопка «Войти как гость» | — |

## Структура
- `Db.cs`, `AppSession.cs`, `AppImages.cs` — подключение, сессия, изображения
- `Product.cs`, `Order.cs` — модели
- `ProductRepository.cs`, `OrderRepository.cs` — запросы к БД
- Формы: `LoginForm`, `ProductsForm`, `ProductCard`, `ProductEditForm`, `OrdersForm`, `OrderCard`, `OrderEditForm`
