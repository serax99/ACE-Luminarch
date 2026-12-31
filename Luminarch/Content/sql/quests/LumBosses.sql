/* Luminarch: how often a player can have the essences of each boss, 20 hours. See SLAYER-STONES.md. Made by creature-tools/citadel.py */

DELETE FROM `quest` WHERE `name` = 'LumBossLugian02';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumBossLugian02', 72000, -1, 'You have defeated Tharkul, Kindled Warlord.', '2026-12-30 00:00:00');
