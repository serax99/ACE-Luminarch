USE `ace_shard`;

ALTER TABLE `biota_properties_position`
  ADD COLUMN `variation` int NULL DEFAULT NULL COMMENT 'Luminarch: the copy of the area this position is in. NULL and 0 are the normal world';
