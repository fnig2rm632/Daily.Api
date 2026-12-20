create table if not exists main.event_types (
    id     bigint generated always as identity primary key,
    title  text not null unique,
    symbol text not null default '•'
);

create table if not exists main.events (
    id              bigint generated always as identity primary key,
    event_type_id   bigint   not null references main.event_types (id),
    user_id         uuid     not null references main.users (id),
    title           text,
    start_date      date     not null,
    repeat_kind     smallint not null default 0 check (repeat_kind in (0, 1, 2)),
    repeat_interval smallint not null default 1 check (repeat_interval between 1 and 60),
    end_date        date,
    note            text,
    amount          numeric(12, 2) check (amount is null or amount > 0),
    expense_type_id bigint references main.expense_types (id),
    constraint events_end_after_start check (end_date is null or end_date >= start_date),
    constraint events_expense_binding check ((amount is null) = (expense_type_id is null))
);

create index if not exists events_user_idx on main.events (user_id, start_date);

alter table main.expense_logs
    add column if not exists event_id   bigint,
    add column if not exists event_date date;

alter table main.expense_logs
    add constraint expense_logs_event_fk foreign key (event_id) references main.events (id) on delete cascade;

create unique index if not exists expense_logs_event_date_uq
    on main.expense_logs (event_id, event_date) where event_id is not null;
