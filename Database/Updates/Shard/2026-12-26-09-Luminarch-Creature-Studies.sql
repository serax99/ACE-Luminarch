USE `ace_shard`;

CREATE TABLE IF NOT EXISTS `creature_study` (
  `creature` varchar(255) NOT NULL COMMENT 'The name. Creatures with the same name share a page on the website',
  `account_id` int unsigned NOT NULL COMMENT 'A character of this account has assessed one',
  `time` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`creature`, `account_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: who has assessed which creature';

CREATE TABLE IF NOT EXISTS `creature_reveal` (
  `creature` varchar(255) NOT NULL,
  `time` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`creature`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: creatures that enough players have assessed. The website shows what works against them, also if it takes more players later';
