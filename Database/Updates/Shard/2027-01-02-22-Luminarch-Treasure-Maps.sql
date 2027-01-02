USE `ace_shard`;

CREATE TABLE IF NOT EXISTS `treasure_dig` (
  `account_id` int unsigned NOT NULL,
  `day` date NOT NULL COMMENT 'UTC',
  `digs` int NOT NULL DEFAULT 0 COMMENT 'The treasures that characters of this account have dug up on that day',
  PRIMARY KEY (`account_id`, `day`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: treasure maps';
