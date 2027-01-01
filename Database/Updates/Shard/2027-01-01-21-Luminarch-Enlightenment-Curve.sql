USE `ace_shard`;

ALTER TABLE `enlightenment_stage`
  ADD COLUMN `item_square` double NOT NULL DEFAULT 0 COMMENT 'With this or item_cube, the number of items is item_square x n^2 + item_cube x (n - item_cube_from)^3, and at least 1. n is the number of the enlightenment',
  ADD COLUMN `item_cube` double NOT NULL DEFAULT 0 COMMENT 'Only counts after item_cube_from',
  ADD COLUMN `item_cube_from` int NOT NULL DEFAULT 0;

/* Only the stages that still have the costs they came with */
UPDATE `enlightenment_stage` SET `item_square` = 0.02, `item_cube` = 0.0002, `item_cube_from` = 150 WHERE `item` = 4500100 AND `item_every` = 5 AND `item_minus` = 0;
