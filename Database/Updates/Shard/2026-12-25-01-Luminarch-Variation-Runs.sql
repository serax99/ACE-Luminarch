USE `ace_shard`;

CREATE TABLE IF NOT EXISTS `variation_run` (
  `id` int NOT NULL AUTO_INCREMENT COMMENT 'The variation is this number, below 0. The database never hands out a number twice',
  `exit_obj_cell_id` int unsigned NOT NULL COMMENT 'Where players and corpses go when the run closes',
  `exit_origin_x` float NOT NULL,
  `exit_origin_y` float NOT NULL,
  `exit_origin_z` float NOT NULL,
  `exit_angles_w` float NOT NULL,
  `exit_angles_x` float NOT NULL,
  `exit_angles_y` float NOT NULL,
  `exit_angles_z` float NOT NULL,
  `exit_variation` int NOT NULL,
  `created` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: private runs that are open. Any found when the server starts are cleared up';
