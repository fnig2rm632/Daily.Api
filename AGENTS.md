# AGENTS.md

Файл читается агентом при каждом запуске в этом репозитории. Здесь правила работы и план,
чтобы не переизобретать конвенции и не спорить заново о принятых решениях.

Обновлён: 2026-12-09

## Проект

Приложение для ведения домашних дел вдвоём: у двоих не совпадают выходные (цикл 2/2, 5/2),
задачи назначаются и закрываются с подтверждением партнёра, ведётся учёт личных и общих денег.
Потребители: Telegram-бот и веб-сайт.

Бэкенд: ASP.NET Core, .NET 10, PostgreSQL 16 (сервер 192.168.31.185, база daily, схема main).

## Стек и версии

MediatR 14.2.0, Dapper 2.1.86, Npgsql 10.0.0, dbup-postgresql 5.0.40, Scalar.AspNetCore 2.17.3,
xUnit 2.9.3, Testcontainers.PostgreSql 4.15.0.

## Жёсткие правила кода

1. Никаких комментариев в коде. Ни объяснительных, ни заглушек, ни TODO.
2. File-scoped namespaces, primary constructors, sealed-сущности, `var` везде, где тип очевиден.
3. Сущность: приватные конструкторы, фабрика `static Create(...)` → `Result<T>`, изменение состояния
   только методами, возвращающими `Result`. Публичных сеттеров нет.
4. Валидация живёт в домене. Репозиторий не валидирует, он только читает и пишет.
5. Репозитории возвращают `Result`/`Result<T>` и ловят три исключения по порядку:
   `NpgsqlException` → `Error.Database.ConnectionFailed`, `TimeoutException` → `Error.Database.TimeoutGateway`,
   `Exception` → `Error.Database.InternalServer` (с логированием исключения).
6. SQL: явный список колонок, никогда `select *`. Алиасы для snake_case в PascalCase.
   Строковый uuid приводить `@id::uuid`. Массивы передавать через `DynamicParameters` и `= any(@x)`.
7. Хендлеры тонкие: проверка входа → вызов репозитория → лог (warning на ошибку, information на успех) → возврат.
8. Контроллеры наследуют `BaseController` и возвращают `HandleResult(...)`, статусы маппятся из `ErrorType`.
9. Типы: DateTime для timestamptz, DateOnly для date, decimal для numeric(12,2).
10. Коммиты делает агент сам, по одному на завершённую фазу или логический кусок. Формат сообщения:
    `feat: ...`, `fix: ...`, `test: ...`, в теле — что и зачем. Пользователь это разрешил и может отменить.

## Структура

```
src/Daily.Domain/Common      Entity, Result, ResultT, Error, ValueObject
src/Daily.Domain/Entities    User, HomeTask, TaskType, UserSchedule, ScheduleException, enum StatusType, enum ExceptionKind
src/Daily.Application        CQRS/{Queries,Commands,Responses}, Interfaces/{Query,Command}
src/Daily.Infrastructure     Persistence/{Query,Command}, Data/{DatabaseInitializer, Migration}
src/Daily.Api                Controllers, Program, DependencyInjection
test/Daily.UnitTests         домен
test/Daily.IntegrationTests  репозитории на Testcontainers
```

Сущность задачи называется `HomeTask`, потому что `Task` конфликтует с `System.Threading.Tasks.Task`.
Таблица при этом `tasks`. В Responses имена обычные: `TaskResponse`.

## Аутентификация

- Схема: HTTP Basic, без токенов и JWT. Клиент присылает `Authorization: Basic base64(login:password)` на каждый
  запрос; сервер проверяет пару через `AuthenticateUserQuery` и bcrypt на каждом обращении.
- Claims: `NameIdentifier` = uuid пользователя, `Name` = login. Текущий пользователь в контроллерах — `CurrentUserId()`.
- `[Authorize]` стоит на `Users`, `TaskTypes`, `Tasks`. Открыты только `POST /auth/login` и в будущем `/health`.
- `creatorId` при создании задачи и `completedBy` при завершении берутся из claims. В телах запросов их больше нет.
- Пароль ходит по сети в base64 — это не шифрование. Допустимо только в локальной сети; при выходе наружу
  обязателен HTTPS и замена схемы. Решение сознательное и временное.

## База

- Схема `main`, журнал миграций DbUp — в `public.schemaversions`.
- Строка подключения: `...;Search Path=main,public`. Только `main` ломает DbUp: он не может создать
  журнал, пока схемы нет.
- Миграции: `ScriptNNNN_Name.sql` в `src/Daily.Infrastructure/Data/Migration`, EmbeddedResource,
  только вперёд, уже применённые файлы не редактируются.
- `users.id` — uuid, генерируется в домене (`Guid.NewGuid()`), в БД есть default на случай ручных вставок.
- Остальные id — `bigint generated always as identity`; вставка без id, id возвращается `returning id`,
  репозиторий отдаёт `Result<long>`.
- Статусы: `status_types` 1 new, 2 in-progress, 3 complete, 4 frozen — совпадает с enum `StatusType`.
- Выходные: `user_schedules(user_id, start_date, weekend_day, job_day)` — длины фаз цикла, `start_date`
  это первый день рабочей фазы. `schedule_exceptions(user_id, date, kind)` перекрывает цикл.
- Расчёт выходного есть в двух местах: домен (`UserSchedule.IsDayOff`) и БД (`main.is_day_off`).
  Расхождение — баг. Меняешь формулу — меняй обе и проверяй тестом.

## План

### Фаза 0 — фундамент

- [x] solution, четыре слоя, миграции 0001/0002, gitignore, compose
- [x] домен: Common, User, TaskType, HomeTask, UserSchedule, ScheduleException, enums
- [x] тесты домена (23 unit) и smoke-тест инфраструктуры на Testcontainers
- [ ] первый коммит (за пользователем)

### Фаза 1 — справочники и пользователи

- [x] `UserQueryRepository`: GetById, GetByLogin, GetAll, GetForUpdate
- [x] `UserCommandRepository`: Add, Update (login + password hash)
- [x] `TaskTypeQueryRepository`, `TaskTypeCommandRepository` (Delete с проверкой использования)
- [x] CQRS: GetUser, GetUsers, CreateUser, RenameUser, ChangePassword, GetTaskType, GetTaskTypes, CreateTaskType, RenameTaskType, DeleteTaskType
- [x] `UsersController`, `TaskTypesController`
- [x] интеграционные тесты на репозитории (11 штук вместе со smoke)

DoD: в Scalar видны users и task-types, интеграционные тесты зелёные, ошибки 400/404 отдают текст домена.

### Фаза 2 — задачи (главный срез)

- [x] `TaskQueryRepository`: GetById, GetList с фильтрами и пагинацией, GetForUpdate
- [x] `TaskCommandRepository`: Add → Result<long>, Update, Delete
- [x] фильтр-DTO: performerId, creatorId, status[], taskTypeId[], dueFrom, dueTo, overdue, priority, complexity, search, sort, page, pageSize
- [x] CQRS: GetTask, GetTasks, CreateTask, UpdateTask, AssignTask, StartTask, CompleteTask, FreezeTask, UnfreezeTask, DeleteTask
- [x] `TasksController`
- [x] интеграция: полный цикл, фильтры, сортировка, пагинация, 8 тестов репозитория

Замечания по поведению:
- Закрытая задача неизменяема: PATCH, assign и смена типа дают 409. Переоткрытия нет по дизайну.
- `creatorId` при создании и `completedBy` при завершении пока приходят в теле, потому что auth ещё нет.
  В фазе 4 оба поля берутся из токена, из контракта они уходят.
- Список `/tasks` отдаёт конверт `{items, page, pageSize, total}`.

DoD: полный цикл задачи через API, `complete_at` и `completed_by` заполняются только через `/complete`.

### Фаза 3 — расписание

- [x] `ScheduleQueryRepository`: GetSchedule, GetExceptions, GetCalendar через `generate_series` + `is_day_off`
- [x] `ScheduleCommandRepository`: UpsertSchedule, AddException, DeleteException
- [x] CQRS + маршруты в `UsersController` (`/users/{id}/schedule`, `/calendar`, `/exceptions`)
- [x] тест паритета: домен и `main.is_day_off` совпадают на 60 днях для 2/2, 5/2 и 3/1

Замечания по поведению:
- `PUT /users/{id}/schedule` — upsert по паре `(user_id, start_date)`. Смена цикла с новой датой начала создаёт
  новую строку, и функция БД берёт последнюю с `start_date <= даты`, то есть история графика сохраняется.
- `GET /users/{id}/calendar` отдаёт каждый день с `dayOff` и `source` = `cycle` или `exception`.
- Период календаря ограничен 366 днями (`Error.Common.PeriodTooLong`).
- `kind` исключения: `work` или `off`, ничего больше не принимается.

DoD: `GET /users/{id}/calendar?from&to` отдаёт дни с флагом выходного, исключения перекрывают цикл.

### Фаза 4 — аутентификация

- [x] хеширование пароля (BCrypt.Net-Next), `BcryptPasswordHasher` в Infrastructure
- [x] `AuthenticateUserQuery` + handler, единая ошибка «Invalid login or password» без раскрытия существования логина
- [x] `BasicAuthenticationHandler`, `AddAuthentication`/`AddAuthorization`, `[Authorize]` на контроллерах
- [x] `POST /api/v1/auth/login` и `GET /api/v1/auth/me`
- [x] `creatorId` и `completedBy` из claims, из контрактов убраны
- [ ] замена схемы на нормальную (токены или cookie) — отдельной задачей, когда пользователь решит

### Фаза 5 — финансы

- [x] `expense_types`: CRUD + запрет удаления используемого типа (409)
- [x] `expense_logs`: список с фильтрами по периоду, пользователю и типу; создание; удаление
- [x] сводка `/finance/summary` с группировкой по категории или по пользователю, total считается на сервере
- [x] `earning_types` + `earning_logs` (список, создание, удаление, запрет удаления используемого типа)
- [x] `account_types`: CRUD, удаление запрещено, если счёт используется в доходах
- [x] `pay_days`: список за период, upsert по паре (текущий пользователь, дата), удаление по дате
- [x] сводка `/finance/summary` принимает `kind=expense|earning` и `groupBy=category|user`

Замечания по поведению:
- Дата-диапазон в списках обязателен; контроллер подставляет текущий месяц, если не передан.
- `expense.userId` и `earning.userId` берутся из Basic-аутентификации, в теле не передаются.
- `sum` в `pay_days` алиасится как `Amount`: колонка названа по модели пользователя, в ответе — нормальное имя.
- `pay_days` меняет только свои записи: пользователь задаёт план по себе, id другого в теле не принимается.

### Фаза 6 — отчёты и клиенты

- [x] `GET /stats/load` — по исполнителям: закрытые и открытые задачи, сумма сложности за период
- [x] `GET /stats/tasks?groupBy=status|type` — разбивка задач за период
- [ ] долги/балансы — только если появится модель разделения расходов (сейчас нет)
- [ ] клиент: бот на Telegram или веб на Vue 3 (решение за пользователем)

Как считается период: закрытые задачи — по `complete_at`, открытые — по `due_date`. Одна и та же логика
в `/stats/load` и `/stats/tasks`, менять — синхронно.

## Принятые решения

- Формат API: вариант B — ресурсные пути (`GET/POST/PATCH/DELETE /api/v1/<plural>`), без глаголов
  create/update/delete в URL. Смена статуса задачи — POST-подресурсами (`/tasks/{id}/start`), потому что
  `PATCH {status}` позволяет обойти правила перехода.
- `BaseController` больше не задаёт маршрут; каждый контроллер объявляет свой `[Route("api/v1/...")]`.
- Пароли: bcrypt (BCrypt.Net-Next, work factor 11) в `BcryptPasswordHasher`, в `users.password` лежит хеш.
- Конверт списка только там, где есть пагинация (tasks, expenses, calendar). Справочники и users — простой массив.

## Открытые вопросы и дефолты

| Вопрос | Решение по умолчанию |
|---|---|
| Auth сейчас или после ядра | после ядра, фаза 4 |
| Формат списков | массив для справочников, `{items, page, pageSize, total}` для пагинируемых |
| Формат ошибок | строка сообщения как в `BaseController`, ProblemDetails позже |
| `created_at/updated_at` | пока нет; при добавлении — миграция 0003, не правка 0001 |
| Фильтр статусов | повторяющийся параметр `status=new&status=in-progress` |
| Сортировка | `sort=dueDate:asc,priority:desc`, whitelist полей |
| `frozen` | замороженная задача, не отменённая |

## Грабли, уже пойманные

1. `Search Path=main` без `public` — DbUp падает на создании журнала.
2. `Task` как имя класса — конфликт с `System.Threading.Tasks.Task`. Используем `HomeTask`.
3. `desc` — зарезервированное слово, колонка называется `description`.
4. `sum` как имя колонки работает, но в запросах лучше алиасить: `sum as amount`.
5. `StatusType` (enum) и `status_id` (smallint): Dapper не сопоставит автоматически, нужен `status_id::int as "Status"` и явное приведение.
6. `ExceptionKind` хранится текстом (`work`/`off`), маппинг в репозитории.
7. `numeric(12,2)` → `decimal`, не double.
8. Проверки в БД (check) — последняя линия обороны, не источник 400. Домен должен отдавать ошибку раньше.
9. NU1903: транзитивный `Microsoft.OpenApi 2.0.0` уязвим, как и в Remby. Лечится явной ссылкой на пропатченную версию.
10. Имя сущности и имя неймспейса конфликтуют: внутри `Daily.Application.CQRS.Commands.User.*` слово `User`
    разрешается в неймспейс, а не в сущность. Лечится алиасом `using UserEntity = Daily.Domain.Entities.User;`.
    То же для TaskType. Затрагивает все команды/запросы, названные как сущность.
11. `Result` и `Result<T>` не конвертируются друг в друга: из `Result` в `Result<T>` возвращается только `added.Error`.
12. Dapper не маппит snake_case сам: свойства DTO и сущностей заполняются только через алиасы `as "Property"`.
    Симптом: `Id` приходит, а `TaskTypeId` = 0, и домен падает на валидации «empty task type id».
13. После правки Infrastructure пересобирай solution, а не только тесты: `dotnet run --no-build` поднимает
    старую `Daily.Infrastructure.dll` из папки Api и ведёт себя как «исправление не применилось».
14. `Update` по сущности с `Id = 0` (создана в памяти, не перезагружена из БД) обновляет ноль строк и даёт
    «Task not found». В тестах и хендлерах загружай через `GetForUpdate`.
15. Параметр метода `exception` конфликтует с переменной в `catch (PostgresException exception)`: внутри catch
    имя начинает означать исключение, а не сущность. Называй параметр `scheduleException`, а ловушки — по типу
    (`npgsqlException`, `postgresException`).
16. Занятый порт 5062 после прошлого `dotnet run` даёт 404 на новые маршруты и выглядит как «контроллеры не
    зарегистрировались». Перед запуском проверять, что процесс остановлен, иначе `--no-build` поднимает старый билд.
17. `psql -tAc` печатает и результат, и `INSERT 0 1`, если команда не `select`. При подстановке id в JSON бери
    `select ... limit 1` или `head -1`, иначе тело запроса ломается.

## Docker

- `docker compose up -d` поднимает `daily_db` (postgres:16, порт 5434) и `daily_api` (порт 8081 → 8080 внутри).
- Миграции применяются при старте контейнера; данные живут в томе `dailyapi_postgres_data`, `docker compose down`
  их не трогает, `down -v` стирает.
- Dockerfile — две стадии. Восстановление пакетов требует копирования ВСЕХ четырёх csproj до `dotnet restore`,
  иначе restore падает на отсутствующих ProjectReference (это дефект шаблона Rider, а не сборки).
- При старте в логах мелькает `libgssapi_krb5.so.2: cannot open shared object file` — Npgsql пробует Kerberos,
  на работу не влияет.
- В чистой базе нет пользователей, а `POST /users` закрыт `[Authorize]`. Пользователей и пароли заводить
  только через `tools/Daily.Tools`, руками в БД писать нельзя: `users.password` хранит bcrypt-хеш, а не пароль.
  ```
  DAILY_CONNECTION="Host=localhost;Port=5434;Database=daily;Username=daily_user;Password=daily_password" \
    dotnet run --project tools/Daily.Tools -- create-user artem 1423
  DAILY_CONNECTION=... dotnet run --project tools/Daily.Tools -- set-password artem 1423
  dotnet run --project tools/Daily.Tools -- hash 1423
  ```
- Две базы: контейнерная (localhost:5434, daily_user) и та, что на 192.168.31.185. Это разные данные.
  API из compose видит только контейнерную; правка во второй на работающее приложение не влияет.

## Клиент

- Веб-клиент живёт отдельным репозиторием: `/home/serafim/RustroverProjects/daily-client`.
- Стек как в `ecommerce-client`: Vue 3.5, TypeScript 6, Vite 8, Pinia 4, vue-router 5, тёмная тема (#282828),
  свои CSS-переменные, без UI-библиотеки. Сервисы в `src/services`, типы в `src/api/types.ts`,
  запросы через `src/api/http.ts`.
- Дев-сервер: `npm run dev` → `http://localhost:5174`, прокси `/api` на `http://localhost:8081`
  (поднятый через compose бэкенд). Другой адрес — переменная `VITE_API_TARGET`.
- Авторизация клиента: HTTP Basic, base64(login:password) в `sessionStorage`. При переходе на cookie-сессию
  меняются только `src/api/http.ts` и `src/stores/auth.ts`.
- Сборка: `npm run build` (vue-tsc + vite), output в `dist`.
- Прод-раздача: `Dockerfile` в клиенте собирает статику на `node:22-alpine` и кладёт её в `nginx:alpine`,
  `nginx.conf` раздаёт SPA с fallback на `index.html` и проксирует `/api/` на `api:8080`.
  Образ собирается в репозитории клиента: `docker build -t daily-client:latest .`
- В `compose.yaml` бэкенда есть сервис `web` (`daily-client:latest`, порт 80), он ходит в `api` по сети
  `daily_network`. Адрес в локальной сети: `http://<lan-ip>/`, API снаружи доступен только через прокси.
- Порты, опубликованные Docker (`80`, `8081`, `5434`), доступны из локальной сети даже при включённом
  файрволе NixOS: Docker вставляет свои правила в обход `networking.firewall`. Процесс, запущенный на хосте
  (например `vite` на 5174), так не пробивается — ему нужен `networking.firewall.allowedTCPPorts`
  и `nixos-rebuild switch`. Поэтому наружу выставлен именно контейнер с nginx, а не дев-сервер.

## Прод

Сервер: Jino VPS, Ubuntu 24.04, OpenVZ, 1 vCPU / 1.5 GB, IP 81.177.141.101, ssh через гейтвей Jino.
Деплой живёт в `/srv/daily`.

Внимание: рабочий адрес для ssh — `340492cce025.vps.myjino.ru` порт `49291` (гейтвей Jino). Пара
«81.177.141.101 + 49291» невозможна (connection refused), а «81.177.141.101 + 22» хотя и работает с домашней
машины, с раннеров GitHub недоступна. В workflow закреплён публичный ключ хоста, потому что `ssh-keyscan`
на раннере иногда не проходит.

```
/srv/daily/compose.yaml    postgres + api, оба в network_mode: host
/srv/daily/.env            POSTGRES_*, API_IMAGE (права 600)
/srv/daily/deploy.sh       переключить тег образа, проверить /health, откатить при провале
/srv/daily/deploy-web.sh   разложить статику из /tmp/qyru-dist в /var/www/qyru с бэкапом
/srv/daily/backups         точка монтирования для дампов
/var/www/qyru              статика клиента, раздаётся nginx с хоста
```

- nginx стоит на хосте (пакет Ubuntu), терминирует TLS сертификатом из `/etc/letsencrypt`, раздаёт статику
  и проксирует `/api/` и `/health` на `127.0.0.1:5080`.
- API слушает `127.0.0.1:5080`, база `127.0.0.1:5432`. Наружу открыты только 80 и 443.
- `network_mode: host` обязателен: ядро Jino не умеет nft-DNAT, поэтому встроенный DNS Docker
  (`127.0.0.11`) не отвечает и контейнеры не видят друг друга по именам сервисов.
- Docker заработал только после `update-alternatives --set iptables /usr/sbin/iptables-nft`.
- IPv6 на сервере выключен (`/etc/sysctl.d/99-disable-ipv6.conf`): Jino выдаёт IPv6-адрес, но внешний
  маршрут по нему висит, из-за чего apt и `docker pull` вставали на нуле. Лечится только отключением,
  все сервисы работают по IPv4.
- 443 снаружи терминирует фронтенд Jino и присылает HTTP на :80. Если в панели выключить их SSL-проксирование,
  сертификат станет нашим (тот же `fullchain.pem`) — тогда `X-Forwarded-Proto` перестаёт врать.
- Бэкапы: `/usr/local/bin/daily-backup.sh`, таймер ежедневно, хранится 14 дней, копия уезжает offsite.

## CI/CD

GitHub Actions, два workflow в каждом репозитории.

```
Daily.Api/.github/workflows/ci.yml       push и PR: restore, build, тесты, артефакт trx
Daily.Api/.github/workflows/deploy.yml   push в main: тесты, сборка образа, push в GHCR, deploy.sh по ssh
daily-client/.github/workflows/ci.yml    push и PR: npm ci, build, артефакт dist
daily-client/.github/workflows/deploy.yml push в main: build, rsync в /tmp/qyru-dist, deploy-web.sh
```

- Образ публикуется в `ghcr.io/fnig2rm632/daily-api` с тегом из первых 12 символов коммита. Сервер его
  тянет сам. Почему не ssh-передача: GitHub-раннер отдаёт на Jino ~130 KB/s (образ ехал 10+ минут),
  а из GHCR сервер качает ~7 MB/s, деплой занимает секунды.
- Пакет в GHCR должен быть публичным, иначе `docker pull` на сервере получает unauthorized. Секретов
  в образе нет, всё приходит через env.
- Секрет репозитория один: `DAILY_KEY` — приватный SSH-ключ деплоя, публичная часть в
  `/root/.ssh/authorized_keys` на сервере. Адрес и порт сервера не секрет и прописаны в `env:` workflow.
- Публичный ключ хоста закреплён в `known_hosts` прямо в workflow: `ssh-keyscan` с раннера GitHub
  не всегда проходит, а закреплённый ключ надёжнее и быстрее.
- Деплой идемпотентен: `deploy.sh <image-ref>` тянет образ, переключает `.env`, поднимает контейнер
  и ждёт `/health`. Откат — `deploy.sh --rollback` (берёт `.previous-image`) или Re-run предыдущего запуска.
- Проверка после выката — `GET /health`: открытый, дергает `select 1` в базе и отдаёт 503, если база
  недоступна. Если health не поднялся за 60 секунд, `deploy.sh` сам возвращает предыдущий образ.
- Environment `production` в настройках репозитория позволяет требовать ручного подтверждения перед деплоем.

## Команды

```
dotnet build Daily.Api.slnx
dotnet test test/Daily.UnitTests --nologo
dotnet test test/Daily.IntegrationTests --nologo
dotnet run --project src/Daily.Api/Daily.Api.csproj
```

Проверка миграций:

```
PGPASSWORD=postgres psql -h 192.168.31.185 -U postgres -d daily \
  -c "select scriptname from public.schemaversions" -c "\dt main.*"
```
