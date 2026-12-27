USE `ace_shard`;

ALTER TABLE `enlightenment_stage`
  ADD COLUMN `luminance_minus` int NOT NULL DEFAULT 0 COMMENT 'The luminance is times the number of the enlightenment, minus this',
  ADD COLUMN `radiance` bigint NOT NULL DEFAULT 0 COMMENT 'Radiance, times the number of the enlightenment, minus radiance_minus',
  ADD COLUMN `radiance_minus` int NOT NULL DEFAULT 0,
  ADD COLUMN `item_every` int NOT NULL DEFAULT 1 COMMENT 'With 5, five enlightenments in a row cost the same number of items, and the next five one more',
  ADD COLUMN `quest_points` bigint NOT NULL DEFAULT 0 COMMENT 'The points of the quest bonus the account must have';

/* One Luminarch Coin more every 5 enlightenments. From 51 on also 10 million luminance more each time, and from 151 on 1,000 Radiance.
   Each stage lasts until the next one, so quest points are needed from there on */
DELETE FROM `enlightenment_stage`;

INSERT INTO `enlightenment_stage` (`first`, `item`, `item_every`, `luminance`, `luminance_minus`, `radiance`, `radiance_minus`, `quest_points`) VALUES
(1, 4500100, 5, 0, 0, 0, 0, 0),
(25, 4500100, 5, 0, 0, 0, 0, 400),
(50, 4500100, 5, 0, 0, 0, 0, 800),
(51, 4500100, 5, 10000000, 50, 0, 0, 800),
(75, 4500100, 5, 10000000, 50, 0, 0, 1200),
(100, 4500100, 5, 10000000, 50, 0, 0, 1600),
(125, 4500100, 5, 10000000, 50, 0, 0, 2000),
(150, 4500100, 5, 10000000, 50, 0, 0, 2400),
(151, 4500100, 5, 10000000, 50, 1000, 150, 2400),
(175, 4500100, 5, 10000000, 50, 1000, 150, 2800),
(200, 4500100, 5, 10000000, 50, 1000, 150, 3200),
(225, 4500100, 5, 10000000, 50, 1000, 150, 3600),
(250, 4500100, 5, 10000000, 50, 1000, 150, 4000),
(275, 4500100, 5, 10000000, 50, 1000, 150, 4500),
(300, 4500100, 5, 10000000, 50, 1000, 150, 5000);
