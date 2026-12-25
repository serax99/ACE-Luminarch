USE `ace_shard`;

CREATE TABLE IF NOT EXISTS `challenge` (
  `name` varchar(32) NOT NULL,
  `type` varchar(16) NOT NULL COMMENT 'damage, defense, wave or speed',
  `title` varchar(100) NOT NULL,
  `enabled` tinyint(1) NOT NULL DEFAULT 0,
  `season` int NOT NULL DEFAULT 1,
  `entrance` varchar(200) NOT NULL COMMENT 'Cell, x, y, z, angles w, x, y, z, variation',
  `seconds` int NOT NULL COMMENT 'damage and speed: the time a player has. wave: the time for each wave. defense: the time between two increases',
  `growth` double NOT NULL DEFAULT 0 COMMENT 'defense: how much stronger the attackers get each time. 0.1 is 10%',
  `min_level` int NOT NULL DEFAULT 1,
  `portal_guid` int unsigned DEFAULT NULL COMMENT 'A placed portal that leads to this challenge',
  `portal_exit` varchar(200) DEFAULT NULL COMMENT 'Where players who used the portal return to',
  PRIMARY KEY (`name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: the Proving Grounds';

CREATE TABLE IF NOT EXISTS `challenge_spawn` (
  `id` int NOT NULL AUTO_INCREMENT,
  `challenge` varchar(32) NOT NULL,
  `wave` int NOT NULL COMMENT '1 or higher. Only wave challenges have more than one',
  `weenie_class_id` int unsigned NOT NULL,
  `count` int NOT NULL,
  `position` varchar(200) NOT NULL,
  PRIMARY KEY (`id`),
  KEY `challenge_idx` (`challenge`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: what appears in a challenge';

CREATE TABLE IF NOT EXISTS `challenge_score` (
  `challenge` varchar(32) NOT NULL,
  `season` int NOT NULL,
  `character_id` int unsigned NOT NULL,
  `character_name` varchar(255) NOT NULL COMMENT 'The name at the time',
  `level` int NOT NULL,
  `score` bigint NOT NULL COMMENT 'damage: the damage. defense and speed: hundredths of a second. wave: cleared waves * 100 + percent of the next one',
  `time` bigint NOT NULL COMMENT 'Hundredths of a second. Decides between equal scores',
  `reached_at` datetime NOT NULL COMMENT 'UTC',
  PRIMARY KEY (`challenge`, `season`, `character_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: the best score of each character in each season of a challenge';
