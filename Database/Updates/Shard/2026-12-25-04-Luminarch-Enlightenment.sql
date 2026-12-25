USE `ace_shard`;

CREATE TABLE IF NOT EXISTS `enlightenment_stage` (
  `first` int NOT NULL COMMENT 'The first enlightenment this stage is for. It ends where the next stage starts',
  `luminance` bigint NOT NULL DEFAULT 0 COMMENT 'Times the number of the enlightenment',
  `item` int unsigned DEFAULT NULL COMMENT 'The weenie class id of the item it costs',
  `item_minus` int NOT NULL DEFAULT 0 COMMENT 'It costs as many items as the number of the enlightenment, minus this',
  `quest` varchar(255) DEFAULT NULL COMMENT 'A quest the character must have completed',
  `auras` bit(1) NOT NULL DEFAULT b'0' COMMENT 'If the character needs all luminance auras',
  `society` bit(1) NOT NULL DEFAULT b'0' COMMENT 'If the character has to be Master of a society',
  PRIMARY KEY (`first`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: what each enlightenment needs';

INSERT IGNORE INTO `enlightenment_stage` (`first`, `luminance`, `auras`, `society`) VALUES
(1, 0, b'0', b'0'), (11, 0, b'1', b'0'), (31, 0, b'1', b'1'), (51, 100000000, b'1', b'1'), (151, 1000000000, b'1', b'1'), (301, 2000000000, b'1', b'1');
