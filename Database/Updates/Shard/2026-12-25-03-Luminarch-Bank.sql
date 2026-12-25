USE `ace_shard`;

CREATE TABLE IF NOT EXISTS `bank_balance` (
  `account_id` int unsigned NOT NULL,
  `currency` varchar(30) NOT NULL COMMENT 'pyreals, luminance, or a currency of bank_item',
  `amount` bigint NOT NULL,
  PRIMARY KEY (`account_id`, `currency`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: what each account has in the bank';

CREATE TABLE IF NOT EXISTS `bank_lock` (
  `account_id` int unsigned NOT NULL,
  PRIMARY KEY (`account_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: accounts whose bank an admin has locked';

CREATE TABLE IF NOT EXISTS `bank_item` (
  `weenie_class_id` int unsigned NOT NULL,
  `currency` varchar(30) NOT NULL,
  PRIMARY KEY (`weenie_class_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: items that can be kept in the bank, besides coins and trade notes. An item with uses counts once for each use left';

CREATE TABLE IF NOT EXISTS `bank_log` (
  `id` bigint unsigned NOT NULL AUTO_INCREMENT,
  `time` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `account_id` int unsigned NOT NULL,
  `character` varchar(255) NOT NULL COMMENT 'Who did it',
  `kind` varchar(20) NOT NULL COMMENT 'deposit, withdraw, transfer, vendor or admin',
  `currency` varchar(30) NOT NULL,
  `change` bigint NOT NULL,
  `balance` bigint NOT NULL COMMENT 'After the change',
  `detail` varchar(255) NOT NULL,
  PRIMARY KEY (`id`),
  KEY `account_id_idx` (`account_id`, `id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: every change to a bank balance';

/* The aged and the durable legendary key open the same chests, with 1 and 10 uses */
INSERT IGNORE INTO `bank_item` (`weenie_class_id`, `currency`) VALUES (48746, 'legendarykeys'), (51954, 'legendarykeys');
