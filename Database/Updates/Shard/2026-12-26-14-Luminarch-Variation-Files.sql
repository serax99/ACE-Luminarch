/* Luminarch: variations. What was the same in a file of Luminarch/Content/variations and in this database when the server last compared them.
   That tells which of the two has changed since. */

CREATE TABLE IF NOT EXISTS `variation_file` (
  `name` varchar(32) NOT NULL COMMENT 'variation/landblock, or portals',
  `hash` char(64) NOT NULL,
  PRIMARY KEY (`name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
