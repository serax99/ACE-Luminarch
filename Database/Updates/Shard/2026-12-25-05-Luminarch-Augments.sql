USE `ace_shard`;

CREATE TABLE IF NOT EXISTS `augment` (
  `name` varchar(32) NOT NULL,
  `cost` bigint NOT NULL COMMENT 'The luminance the first one costs',
  `step` bigint NOT NULL COMMENT 'How much more each one costs than the one before it',
  `max` int NOT NULL COMMENT 'The most a character can buy',
  `effect` double NOT NULL DEFAULT 1 COMMENT 'Multiplies what it does',
  PRIMARY KEY (`name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: the augmentations that players buy with luminance';

INSERT IGNORE INTO `augment` (`name`, `cost`, `step`, `max`) VALUES
('Creature', 100000, 100000, 4000), ('Item', 100000, 100000, 4000), ('Life', 100000, 100000, 4000), ('War', 100000, 100000, 4000), ('Void', 100000, 100000, 4000),
('Melee', 100000, 100000, 4000), ('Missile', 100000, 100000, 4000), ('Summon', 100000, 100000, 4000),
('MeleeDefense', 100000, 100000, 4000), ('MissileDefense', 100000, 100000, 4000), ('MagicDefense', 100000, 100000, 4000),
('Duration', 100000, 100000, 4000), ('Specialize', 1000000, 1000000, 266);
