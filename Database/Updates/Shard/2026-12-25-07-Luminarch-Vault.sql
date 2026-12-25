USE `ace_shard`;

/* The items themselves stay in `biota`. Property 45000 of biota_properties_i_i_d is the account whose vault an item is in */

CREATE TABLE IF NOT EXISTS `vault_account` (
  `account_id` int unsigned NOT NULL,
  `extra_slots` int NOT NULL DEFAULT 0 COMMENT 'Added to the setting vault_slots',
  `locked` bit(1) NOT NULL DEFAULT b'0',
  PRIMARY KEY (`account_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: accounts whose vault an admin has changed';

CREATE TABLE IF NOT EXISTS `vault_log` (
  `id` bigint unsigned NOT NULL AUTO_INCREMENT,
  `time` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `account_id` int unsigned NOT NULL,
  `character` varchar(255) NOT NULL COMMENT 'Who did it',
  `kind` varchar(20) NOT NULL COMMENT 'deposit or withdraw',
  `item_guid` int unsigned NOT NULL,
  `weenie_class_id` int unsigned NOT NULL,
  `item_name` varchar(255) NOT NULL,
  `amount` int NOT NULL,
  PRIMARY KEY (`id`),
  KEY `account_id_idx` (`account_id`, `id`),
  KEY `item_guid_idx` (`item_guid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: everything that went into or out of a vault';
