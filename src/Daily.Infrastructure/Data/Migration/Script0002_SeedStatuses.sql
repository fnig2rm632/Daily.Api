insert into main.status_types (title)
values ('new'), ('in-progress'), ('complete'), ('frozen')
on conflict (title) do nothing;
