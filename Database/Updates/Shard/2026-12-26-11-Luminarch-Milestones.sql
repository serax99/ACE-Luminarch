USE `ace_shard`;

CREATE TABLE IF NOT EXISTS `milestone` (
  `account_id` int unsigned NOT NULL,
  `milestone` varchar(60) NOT NULL COMMENT 'The id in achievements.json',
  `reached` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `claimed` datetime DEFAULT NULL COMMENT 'When the rewards were paid. NULL if they are still waiting',
  PRIMARY KEY (`account_id`, `milestone`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: the milestones that accounts have reached. They keep them, also if one takes more points later';
