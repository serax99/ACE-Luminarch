USE `ace_shard`;

CREATE TABLE IF NOT EXISTS `weekly_dungeon_win` (
  `account_id` int unsigned NOT NULL,
  `week` date NOT NULL COMMENT 'The Monday it began on, UTC',
  `character_id` int unsigned NOT NULL,
  `dungeon` varchar(100) NOT NULL,
  `tier` int NOT NULL DEFAULT 0 COMMENT '1 to 10 in a hard dungeon, or 0',
  `won_at` datetime NOT NULL COMMENT 'UTC',
  PRIMARY KEY (`account_id`, `week`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: dungeons of the week. Who was paid in which week';
