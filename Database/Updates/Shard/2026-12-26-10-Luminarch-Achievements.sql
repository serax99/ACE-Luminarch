USE `ace_shard`;

CREATE TABLE IF NOT EXISTS `achievement_count` (
  `account_id` int unsigned NOT NULL,
  `kind` varchar(30) NOT NULL COMMENT 'experience, luminance, pyreals or kills',
  `amount` decimal(28,0) NOT NULL COMMENT 'All that the characters of the account have earned',
  PRIMARY KEY (`account_id`, `kind`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: what counts for the achievements of an account';

CREATE TABLE IF NOT EXISTS `achievement_rank` (
  `account_id` int unsigned NOT NULL,
  `achievement` varchar(60) NOT NULL COMMENT 'The id in achievements.json',
  `rank` int NOT NULL COMMENT '1 is the first one',
  `time` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`account_id`, `achievement`, `rank`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: the ranks that accounts have reached. They keep them, also if a rank takes more later';

/* Existing characters start with the experience they have now, and with all their kills.
   Past the end of the number, the exact experience is text: see Luminarch/LEVELS.md */
INSERT IGNORE INTO `achievement_count` (`account_id`, `kind`, `amount`)
SELECT c.`account_Id`, 'experience', SUM(COALESCE(CAST(s.`value` AS DECIMAL(28,0)), x.`value`))
FROM `character` c
JOIN `biota_properties_int64` x ON x.`object_Id` = c.`id` AND x.`type` = 1
LEFT JOIN `biota_properties_string` s ON s.`object_Id` = c.`id` AND s.`type` = 45000
GROUP BY c.`account_Id`;

INSERT IGNORE INTO `achievement_count` (`account_id`, `kind`, `amount`)
SELECT c.`account_Id`, 'kills', SUM(k.`value`)
FROM `character` c
JOIN `biota_properties_int` k ON k.`object_Id` = c.`id` AND k.`type` = 207
GROUP BY c.`account_Id`;
