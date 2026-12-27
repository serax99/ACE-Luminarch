USE `ace_shard`;

CREATE TABLE IF NOT EXISTS `portal_milestone` (
  `guid` int unsigned NOT NULL,
  `weenie_class_id` int unsigned NOT NULL COMMENT 'If something else has this guid later, the row is ignored',
  `milestone` varchar(60) NOT NULL COMMENT 'The id in achievements.json',
  PRIMARY KEY (`guid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: the portals of the normal world that only accounts with a milestone can use';

ALTER TABLE `variation_landblock_instance`
  ADD COLUMN `portal_milestone` varchar(60) DEFAULT NULL COMMENT 'For a portal: the id of the milestone it asks for';
