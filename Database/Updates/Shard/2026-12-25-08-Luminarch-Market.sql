USE `ace_shard`;

CREATE TABLE IF NOT EXISTS `market_listing` (
  `id` int unsigned NOT NULL,
  `status` varchar(10) NOT NULL COMMENT 'active, sold, cancelled or invalid',
  `created` datetime NOT NULL,
  `closed` datetime NULL,
  `seller_account_id` int unsigned NOT NULL,
  `seller` varchar(255) NOT NULL COMMENT 'The character',
  `item_guid` int unsigned NOT NULL COMMENT 'While it is active, the item is in the vault of the seller',
  `price` bigint NOT NULL COMMENT 'In pyreals, for the whole stack',
  `fee` bigint NOT NULL DEFAULT 0 COMMENT 'The part of the price the seller did not get',
  `buyer_account_id` int unsigned NULL,
  `buyer` varchar(255) NULL,
  `item` mediumtext NOT NULL COMMENT 'What the item was like when it was listed, as JSON',
  PRIMARY KEY (`id`),
  KEY `status_idx` (`status`),
  KEY `seller_idx` (`seller_account_id`, `id`),
  KEY `buyer_idx` (`buyer_account_id`, `id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Luminarch: what is and was for sale on the market';
