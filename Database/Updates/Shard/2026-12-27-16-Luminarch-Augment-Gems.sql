USE `ace_shard`;

ALTER TABLE `augment` ADD COLUMN `gem_step` int NOT NULL DEFAULT 10 COMMENT 'After so many, each one takes one gem more than before. 0 for always one';

UPDATE `augment` SET `gem_step` = 1 WHERE `name` = 'Specialize';

/* The coin that players buy for MMDs, and pay for gems with */
INSERT IGNORE INTO `bank_item` (`weenie_class_id`, `currency`) VALUES (4500100, 'coins');
