-- Пользователь pvz создаётся образом MariaDB (MARIADB_USER); даём права на обе БД
GRANT ALL PRIVILEGES ON `PickupPointDB`.*      TO 'pvz'@'%';
GRANT ALL PRIVILEGES ON `PickupPointDB_Test`.* TO 'pvz'@'%';
FLUSH PRIVILEGES;
