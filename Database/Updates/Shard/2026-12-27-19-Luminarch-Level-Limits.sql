USE `ace_shard`;

/* Portals let in players above their highest level, so that everybody can still do the quests inside. ACE saves its default of TRUE when the server first starts */
UPDATE `config_properties_boolean` SET `value` = 0 WHERE `key` = 'use_portal_max_level_requirement';
