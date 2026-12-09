create schema if not exists main;

create table if not exists main.status_types (
    id    smallint generated always as identity primary key,
    title text not null unique
);

create table if not exists main.task_types (
    id    bigint generated always as identity primary key,
    title text not null unique
);

create table if not exists main.users (
    id       uuid primary key default gen_random_uuid(),
    login    text not null,
    password text not null
);

create unique index if not exists users_login_uniq on main.users (lower(login));

create table if not exists main.tasks (
    id                bigint generated always as identity primary key,
    task_type_id      bigint   not null references main.task_types (id),
    status_id         smallint not null references main.status_types (id),
    user_performer_id uuid     not null references main.users (id),
    user_creator_id   uuid     not null references main.users (id),
    due_date          date,
    priority          smallint not null default 3 check (priority between 1 and 5),
    complexity        smallint not null default 3 check (complexity between 1 and 5),
    description       text,
    complete_at       timestamptz,
    completed_by      uuid references main.users (id),
    constraint tasks_completed_by_required check (complete_at is null or completed_by is not null)
);

create index if not exists tasks_due_open_idx on main.tasks (due_date) where complete_at is null;
create index if not exists tasks_performer_idx on main.tasks (user_performer_id, due_date);
create index if not exists tasks_status_idx on main.tasks (status_id);

create table if not exists main.user_schedules (
    user_id     uuid     not null references main.users (id),
    start_date  date     not null,
    weekend_day smallint not null check (weekend_day >= 1),
    job_day     smallint not null check (job_day >= 0),
    primary key (user_id, start_date)
);

create table if not exists main.schedule_exceptions (
    id      bigint generated always as identity primary key,
    user_id uuid   not null references main.users (id),
    date    date   not null,
    kind    text   not null check (kind in ('work', 'off')),
    note    text,
    unique (user_id, date)
);

create or replace function main.is_day_off(p_user_id uuid, p_date date)
returns boolean
language sql
stable
as $$
    select coalesce(
        (select case e.kind when 'off' then true else false end
           from main.schedule_exceptions e
          where e.user_id = p_user_id
            and e.date = p_date),
        (select case
                    when mod(p_date - s.start_date, s.job_day + s.weekend_day) < s.job_day then false
                    else true
                end
           from main.user_schedules s
          where s.user_id = p_user_id
            and s.start_date <= p_date
          order by s.start_date desc
          limit 1),
        false);
$$;

create table if not exists main.pay_days (
    user_id uuid           not null references main.users (id),
    date    date           not null,
    sum     numeric(12, 2) not null check (sum >= 0),
    primary key (user_id, date)
);

create table if not exists main.expense_types (
    id    bigint generated always as identity primary key,
    title text not null unique
);

create table if not exists main.expense_logs (
    id              bigint generated always as identity primary key,
    date            date           not null,
    expense_type_id bigint         not null references main.expense_types (id),
    user_id         uuid           not null references main.users (id),
    cost            numeric(12, 2) not null check (cost > 0),
    description     text
);

create index if not exists expense_logs_date_idx on main.expense_logs (date);

create table if not exists main.account_types (
    id    bigint generated always as identity primary key,
    title text not null unique
);

create table if not exists main.earning_types (
    id    bigint generated always as identity primary key,
    title text not null unique
);

create table if not exists main.earning_logs (
    id              bigint generated always as identity primary key,
    date            date           not null,
    earning_type_id bigint         not null references main.earning_types (id),
    user_id         uuid           not null references main.users (id),
    account_in_id   bigint         not null references main.account_types (id),
    account_out_id  bigint         not null references main.account_types (id),
    cost            numeric(12, 2) not null check (cost > 0),
    description     text
);

create index if not exists earning_logs_date_idx on main.earning_logs (date);
