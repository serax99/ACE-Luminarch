USE `ace_shard`;

/* Augmentations take one gem and luminance now, and Radiance after 1,000 of a kind */
ALTER TABLE `augment`
  DROP COLUMN `step`,
  MODIFY COLUMN `cost` bigint NOT NULL COMMENT 'The luminance of the first one. The others cost this times their number to the power of curve',
  ADD COLUMN `curve` double NOT NULL DEFAULT 1.25 COMMENT '1 is a straight line, and higher makes later ones dearer' AFTER `cost`,
  ALTER COLUMN `gem_step` SET DEFAULT 0,
  ADD COLUMN `radiance` bigint NOT NULL DEFAULT 5 COMMENT 'How much more Radiance each one costs after radiance_from',
  ADD COLUMN `radiance_from` int NOT NULL DEFAULT 1000 COMMENT 'The last one without Radiance';

UPDATE `augment` SET `cost` = 50000, `gem_step` = 0 WHERE `name` <> 'Specialize';
UPDATE `augment` SET `cost` = 1000000, `gem_step` = 0 WHERE `name` = 'Specialize';
