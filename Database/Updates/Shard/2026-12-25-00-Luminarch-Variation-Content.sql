USE `ace_shard`;

CREATE TABLE IF NOT EXISTS `variation_landblock` (
  `variation` int NOT NULL COMMENT 'The variation, 1 or higher',
  `landblock` int unsigned NOT NULL,
  `encounters` tinyint(1) NOT NULL DEFAULT '1' COMMENT 'Do the random encounters of the normal world spawn here too?',
  `last_modified` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`variation`, `landblock`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: landblocks that have their own objects in a variation. All others have those of the normal world';

CREATE TABLE IF NOT EXISTS `variation_landblock_instance` (
  `variation` int NOT NULL,
  `guid` int unsigned NOT NULL COMMENT '0x7, the landblock, and a number up to 0xFFF. Objects in the world have another, temporary guid',
  `weenie_class_id` int unsigned NOT NULL,
  `obj_cell_id` int unsigned NOT NULL,
  `origin_x` float NOT NULL,
  `origin_y` float NOT NULL,
  `origin_z` float NOT NULL,
  `angles_w` float NOT NULL,
  `angles_x` float NOT NULL,
  `angles_y` float NOT NULL,
  `angles_z` float NOT NULL,
  `is_link_child` tinyint(1) NOT NULL,
  `portal_variation` int DEFAULT NULL COMMENT 'For a portal: the variation it leads to. NULL is the default',
  PRIMARY KEY (`variation`, `guid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: objects placed in a variation';

CREATE TABLE IF NOT EXISTS `variation_landblock_instance_link` (
  `variation` int NOT NULL,
  `parent_guid` int unsigned NOT NULL,
  `child_guid` int unsigned NOT NULL,
  PRIMARY KEY (`variation`, `parent_guid`, `child_guid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: links between objects placed in a variation';

CREATE TABLE IF NOT EXISTS `variation_portal` (
  `guid` int unsigned NOT NULL COMMENT 'A portal placed in the normal world',
  `weenie_class_id` int unsigned NOT NULL COMMENT 'If another object has this guid by now, this row is ignored',
  `variation` int NOT NULL COMMENT 'The variation it leads to',
  PRIMARY KEY (`guid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: portals of the normal world that lead to a variation';
