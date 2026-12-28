USE `ace_shard`;

/* With this on, void curses made everybody do up to 100 times the damage to a monster. ACE saves its default of TRUE when the server first starts */
UPDATE `config_properties_boolean` SET `value` = 0 WHERE `key` = 'allow_negative_rating_curve';
