USE `ace_shard`;

CREATE TABLE IF NOT EXISTS `quest_bonus` (
  `account_id` int unsigned NOT NULL,
  `quest` varchar(255) NOT NULL,
  `completed` tinyint(1) NOT NULL COMMENT '0: a character of the account has received the quest. 1: one has completed it',
  PRIMARY KEY (`account_id`, `quest`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: the quests that count for the quest bonus of an account';

CREATE TABLE IF NOT EXISTS `quest_bonus_excluded` (
  `quest` varchar(255) NOT NULL COMMENT 'The name of a quest. With * at the end, all quests that start with this',
  PRIMARY KEY (`quest`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: quests that give no quest bonus';

/* What the existing characters have done counts too */
INSERT IGNORE INTO `quest_bonus` (`account_id`, `quest`, `completed`)
SELECT c.`account_Id`, q.`quest_Name`, MAX(q.`num_Times_Completed` <> 0)
FROM `character_properties_quest_registry` q
JOIN `character` c ON c.`id` = q.`character_Id`
GROUP BY c.`account_Id`, q.`quest_Name`;
