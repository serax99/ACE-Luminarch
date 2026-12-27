USE `ace_shard`;

ALTER TABLE `achievement_rank`
  ADD COLUMN `claimed` datetime DEFAULT NULL COMMENT 'When the rewards of the rank were paid. NULL if they are still waiting, or if there were none';
