alter table main.tasks
    add column if not exists created_at timestamptz not null default now();
