/* Luminarch: Captain K'rank gives a character each of his seven errands once, in a random order. After that he picks any of them, as in ACE.
   This changes ACE's K'rank in place, so that ACE's changes to the rest of him stay. LumKrank<errand> is set when he pays for the errand.
   He also skips an errand that somebody has taken but not brought back, as long as there is another one. */

DELETE FROM `quest` WHERE `name` = 'LumKrankCollectionArmoredillo';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumKrankCollectionArmoredillo', 0, 1, 'Captain K''rank paid for the armoredillo hides', '2026-12-26 00:00:00');

DELETE FROM `quest` WHERE `name` = 'LumKrankCollectionGolem';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumKrankCollectionGolem', 0, 1, 'Captain K''rank paid for the golem hearts', '2026-12-26 00:00:00');

DELETE FROM `quest` WHERE `name` = 'LumKrankCollectionSclavus';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumKrankCollectionSclavus', 0, 1, 'Captain K''rank paid for the sclavus trophies', '2026-12-26 00:00:00');

DELETE FROM `quest` WHERE `name` = 'LumKrankDeliveryMacNiall';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumKrankDeliveryMacNiall', 0, 1, 'Captain K''rank paid for the errand to MacNiall', '2026-12-26 00:00:00');

DELETE FROM `quest` WHERE `name` = 'LumKrankDeliveryStonehold';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumKrankDeliveryStonehold', 0, 1, 'Captain K''rank paid for the errand to the Beach Fort', '2026-12-26 00:00:00');

DELETE FROM `quest` WHERE `name` = 'LumKrankDeliveryDryreach';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumKrankDeliveryDryreach', 0, 1, 'Captain K''rank paid for the errand to Dryreach', '2026-12-26 00:00:00');

DELETE FROM `quest` WHERE `name` = 'LumKrankDeliveryWaiJhou';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumKrankDeliveryWaiJhou', 0, 1, 'Captain K''rank paid for the errand to Wai Jhou', '2026-12-26 00:00:00');

/* what this file added before */
DELETE a FROM `weenie_properties_emote_action` a JOIN `weenie_properties_emote` e ON e.`id` = a.`emote_Id` WHERE e.`object_Id` = 28515 AND a.`type` = 22 /* StampQuest */ AND a.`message` LIKE 'LumKrank%';
DELETE FROM `weenie_properties_emote` WHERE `object_Id` = 28515 AND (`quest` LIKE 'LumKrank%' OR `quest` LIKE 'Krank%@From%');

/* CollectionArmoredillo: remember that he paid for it, and ask before he picks it */
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
SELECT e.`id`, (SELECT MAX(b.`order`) + 1 FROM `weenie_properties_emote_action` b WHERE b.`emote_Id` = e.`id`), 22 /* StampQuest */, 0, 1, 'LumKrankCollectionArmoredillo' FROM `weenie_properties_emote` e WHERE e.`object_Id` = 28515 AND e.`category` = 6 /* Give */ AND e.`weenie_Class_Id` = 28523;
UPDATE `weenie_properties_emote_action` a JOIN `weenie_properties_emote` e ON e.`id` = a.`emote_Id` SET a.`message` = 'LumKrankCollectionArmoredillo@FromCollectionArmoredillo'
WHERE e.`object_Id` = 28515 AND e.`category` = 32 /* GotoSet */ AND e.`quest` = 'KrankyQuests' AND a.`type` = 21 /* InqQuest */ AND a.`message` = 'KrankCollectionArmoredillo';

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankCollectionArmoredillo@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionArmoredillo@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankCollectionArmoredillo@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankCollectionArmoredillo@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionGolem@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankCollectionArmoredillo@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionGolem@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankCollectionGolem@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionGolem@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankCollectionGolem@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankCollectionGolem@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionSclavus@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankCollectionGolem@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionSclavus@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankCollectionSclavus@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionSclavus@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankCollectionSclavus@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankCollectionSclavus@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryMacNiall@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankCollectionSclavus@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryMacNiall@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryMacNiall@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryMacNiall@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryMacNiall@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryMacNiall@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryStonehold@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryMacNiall@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryStonehold@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryStonehold@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryStonehold@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryStonehold@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryStonehold@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryDryreach@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryStonehold@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryDryreach@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryDryreach@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryDryreach@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryDryreach@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryDryreach@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryWaiJhou@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryDryreach@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryWaiJhou@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryWaiJhou@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryWaiJhou@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryWaiJhou@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryWaiJhou@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryWaiJhou@FromCollectionArmoredillo');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionArmoredillo');

/* CollectionGolem: remember that he paid for it, and ask before he picks it */
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
SELECT e.`id`, (SELECT MAX(b.`order`) + 1 FROM `weenie_properties_emote_action` b WHERE b.`emote_Id` = e.`id`), 22 /* StampQuest */, 0, 1, 'LumKrankCollectionGolem' FROM `weenie_properties_emote` e WHERE e.`object_Id` = 28515 AND e.`category` = 6 /* Give */ AND e.`weenie_Class_Id` = 28518;
UPDATE `weenie_properties_emote_action` a JOIN `weenie_properties_emote` e ON e.`id` = a.`emote_Id` SET a.`message` = 'LumKrankCollectionGolem@FromCollectionGolem'
WHERE e.`object_Id` = 28515 AND e.`category` = 32 /* GotoSet */ AND e.`quest` = 'KrankyQuests' AND a.`type` = 21 /* InqQuest */ AND a.`message` = 'KrankCollectionGolem';

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankCollectionGolem@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionGolem@FromCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankCollectionGolem@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankCollectionGolem@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionSclavus@FromCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankCollectionGolem@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionSclavus@FromCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankCollectionSclavus@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionSclavus@FromCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankCollectionSclavus@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankCollectionSclavus@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryMacNiall@FromCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankCollectionSclavus@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryMacNiall@FromCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryMacNiall@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryMacNiall@FromCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryMacNiall@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryMacNiall@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryStonehold@FromCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryMacNiall@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryStonehold@FromCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryStonehold@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryStonehold@FromCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryStonehold@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryStonehold@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryDryreach@FromCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryStonehold@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryDryreach@FromCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryDryreach@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryDryreach@FromCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryDryreach@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryDryreach@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryWaiJhou@FromCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryDryreach@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryWaiJhou@FromCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryWaiJhou@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryWaiJhou@FromCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryWaiJhou@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryWaiJhou@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionArmoredillo@FromCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryWaiJhou@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionArmoredillo@FromCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankCollectionArmoredillo@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionArmoredillo@FromCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankCollectionArmoredillo@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankCollectionArmoredillo@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankCollectionArmoredillo@FromCollectionGolem');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionGolem');

/* CollectionSclavus: remember that he paid for it, and ask before he picks it */
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
SELECT e.`id`, (SELECT MAX(b.`order`) + 1 FROM `weenie_properties_emote_action` b WHERE b.`emote_Id` = e.`id`), 22 /* StampQuest */, 0, 1, 'LumKrankCollectionSclavus' FROM `weenie_properties_emote` e WHERE e.`object_Id` = 28515 AND e.`category` = 6 /* Give */ AND e.`weenie_Class_Id` = 28519;
UPDATE `weenie_properties_emote_action` a JOIN `weenie_properties_emote` e ON e.`id` = a.`emote_Id` SET a.`message` = 'LumKrankCollectionSclavus@FromCollectionSclavus'
WHERE e.`object_Id` = 28515 AND e.`category` = 32 /* GotoSet */ AND e.`quest` = 'KrankyQuests' AND a.`type` = 21 /* InqQuest */ AND a.`message` = 'KrankCollectionSclavus';

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankCollectionSclavus@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionSclavus@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankCollectionSclavus@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankCollectionSclavus@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryMacNiall@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankCollectionSclavus@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryMacNiall@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryMacNiall@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryMacNiall@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryMacNiall@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryMacNiall@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryStonehold@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryMacNiall@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryStonehold@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryStonehold@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryStonehold@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryStonehold@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryStonehold@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryDryreach@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryStonehold@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryDryreach@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryDryreach@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryDryreach@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryDryreach@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryDryreach@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryWaiJhou@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryDryreach@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryWaiJhou@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryWaiJhou@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryWaiJhou@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryWaiJhou@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryWaiJhou@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionArmoredillo@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryWaiJhou@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionArmoredillo@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankCollectionArmoredillo@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionArmoredillo@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankCollectionArmoredillo@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankCollectionArmoredillo@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionGolem@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankCollectionArmoredillo@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionGolem@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankCollectionGolem@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionGolem@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankCollectionGolem@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankCollectionGolem@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankCollectionGolem@FromCollectionSclavus');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionSclavus');

/* DeliveryMacNiall: remember that he paid for it, and ask before he picks it */
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
SELECT e.`id`, (SELECT MAX(b.`order`) + 1 FROM `weenie_properties_emote_action` b WHERE b.`emote_Id` = e.`id`), 22 /* StampQuest */, 0, 1, 'LumKrankDeliveryMacNiall' FROM `weenie_properties_emote` e WHERE e.`object_Id` = 28515 AND e.`category` = 6 /* Give */ AND e.`weenie_Class_Id` = 28525;
UPDATE `weenie_properties_emote_action` a JOIN `weenie_properties_emote` e ON e.`id` = a.`emote_Id` SET a.`message` = 'LumKrankDeliveryMacNiall@FromDeliveryMacNiall'
WHERE e.`object_Id` = 28515 AND e.`category` = 32 /* GotoSet */ AND e.`quest` = 'KrankyQuests' AND a.`type` = 21 /* InqQuest */ AND a.`message` = 'KrankDeliveryMacNiall';

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryMacNiall@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryMacNiall@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryMacNiall@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryMacNiall@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryStonehold@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryMacNiall@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryStonehold@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryStonehold@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryStonehold@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryStonehold@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryStonehold@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryDryreach@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryStonehold@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryDryreach@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryDryreach@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryDryreach@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryDryreach@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryDryreach@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryWaiJhou@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryDryreach@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryWaiJhou@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryWaiJhou@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryWaiJhou@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryWaiJhou@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryWaiJhou@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionArmoredillo@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryWaiJhou@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionArmoredillo@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankCollectionArmoredillo@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionArmoredillo@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankCollectionArmoredillo@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankCollectionArmoredillo@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionGolem@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankCollectionArmoredillo@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionGolem@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankCollectionGolem@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionGolem@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankCollectionGolem@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankCollectionGolem@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionSclavus@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankCollectionGolem@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionSclavus@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankCollectionSclavus@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionSclavus@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankCollectionSclavus@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankCollectionSclavus@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankCollectionSclavus@FromDeliveryMacNiall');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryMacNiall');

/* DeliveryStonehold: remember that he paid for it, and ask before he picks it */
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
SELECT e.`id`, (SELECT MAX(b.`order`) + 1 FROM `weenie_properties_emote_action` b WHERE b.`emote_Id` = e.`id`), 22 /* StampQuest */, 0, 1, 'LumKrankDeliveryStonehold' FROM `weenie_properties_emote` e WHERE e.`object_Id` = 28515 AND e.`category` = 6 /* Give */ AND e.`weenie_Class_Id` = 28524;
UPDATE `weenie_properties_emote_action` a JOIN `weenie_properties_emote` e ON e.`id` = a.`emote_Id` SET a.`message` = 'LumKrankDeliveryStonehold@FromDeliveryStonehold'
WHERE e.`object_Id` = 28515 AND e.`category` = 32 /* GotoSet */ AND e.`quest` = 'KrankyQuests' AND a.`type` = 21 /* InqQuest */ AND a.`message` = 'KrankDeliveryStonehold';

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryStonehold@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryStonehold@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryStonehold@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryStonehold@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryDryreach@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryStonehold@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryDryreach@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryDryreach@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryDryreach@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryDryreach@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryDryreach@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryWaiJhou@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryDryreach@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryWaiJhou@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryWaiJhou@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryWaiJhou@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryWaiJhou@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryWaiJhou@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionArmoredillo@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryWaiJhou@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionArmoredillo@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankCollectionArmoredillo@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionArmoredillo@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankCollectionArmoredillo@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankCollectionArmoredillo@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionGolem@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankCollectionArmoredillo@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionGolem@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankCollectionGolem@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionGolem@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankCollectionGolem@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankCollectionGolem@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionSclavus@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankCollectionGolem@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionSclavus@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankCollectionSclavus@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionSclavus@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankCollectionSclavus@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankCollectionSclavus@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryMacNiall@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankCollectionSclavus@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryMacNiall@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryMacNiall@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryMacNiall@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryMacNiall@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryMacNiall@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryMacNiall@FromDeliveryStonehold');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryStonehold');

/* DeliveryDryreach: remember that he paid for it, and ask before he picks it */
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
SELECT e.`id`, (SELECT MAX(b.`order`) + 1 FROM `weenie_properties_emote_action` b WHERE b.`emote_Id` = e.`id`), 22 /* StampQuest */, 0, 1, 'LumKrankDeliveryDryreach' FROM `weenie_properties_emote` e WHERE e.`object_Id` = 28515 AND e.`category` = 6 /* Give */ AND e.`weenie_Class_Id` = 28517;
UPDATE `weenie_properties_emote_action` a JOIN `weenie_properties_emote` e ON e.`id` = a.`emote_Id` SET a.`message` = 'LumKrankDeliveryDryreach@FromDeliveryDryreach'
WHERE e.`object_Id` = 28515 AND e.`category` = 32 /* GotoSet */ AND e.`quest` = 'KrankyQuests' AND a.`type` = 21 /* InqQuest */ AND a.`message` = 'KrankDeliveryDryreach';

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryDryreach@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryDryreach@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryDryreach@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryDryreach@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryWaiJhou@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryDryreach@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryWaiJhou@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryWaiJhou@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryWaiJhou@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryWaiJhou@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryWaiJhou@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionArmoredillo@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryWaiJhou@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionArmoredillo@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankCollectionArmoredillo@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionArmoredillo@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankCollectionArmoredillo@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankCollectionArmoredillo@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionGolem@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankCollectionArmoredillo@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionGolem@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankCollectionGolem@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionGolem@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankCollectionGolem@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankCollectionGolem@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionSclavus@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankCollectionGolem@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionSclavus@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankCollectionSclavus@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionSclavus@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankCollectionSclavus@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankCollectionSclavus@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryMacNiall@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankCollectionSclavus@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryMacNiall@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryMacNiall@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryMacNiall@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryMacNiall@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryMacNiall@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryStonehold@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryMacNiall@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryStonehold@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryStonehold@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryStonehold@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryStonehold@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryStonehold@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryStonehold@FromDeliveryDryreach');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryDryreach');

/* DeliveryWaiJhou: remember that he paid for it, and ask before he picks it */
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
SELECT e.`id`, (SELECT MAX(b.`order`) + 1 FROM `weenie_properties_emote_action` b WHERE b.`emote_Id` = e.`id`), 22 /* StampQuest */, 0, 1, 'LumKrankDeliveryWaiJhou' FROM `weenie_properties_emote` e WHERE e.`object_Id` = 28515 AND e.`category` = 6 /* Give */ AND e.`weenie_Class_Id` = 28527;
UPDATE `weenie_properties_emote_action` a JOIN `weenie_properties_emote` e ON e.`id` = a.`emote_Id` SET a.`message` = 'LumKrankDeliveryWaiJhou@FromDeliveryWaiJhou'
WHERE e.`object_Id` = 28515 AND e.`category` = 32 /* GotoSet */ AND e.`quest` = 'KrankyQuests' AND a.`type` = 21 /* InqQuest */ AND a.`message` = 'KrankDeliveryWaiJhou';

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryWaiJhou@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryWaiJhou@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryWaiJhou@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryWaiJhou@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionArmoredillo@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryWaiJhou@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionArmoredillo@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankCollectionArmoredillo@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionArmoredillo@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankCollectionArmoredillo@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionArmoredillo');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankCollectionArmoredillo@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionGolem@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankCollectionArmoredillo@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionGolem@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankCollectionGolem@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionGolem@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankCollectionGolem@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionGolem');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankCollectionGolem@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionSclavus@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankCollectionGolem@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankCollectionSclavus@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankCollectionSclavus@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionSclavus@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankCollectionSclavus@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankCollectionSclavus');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankCollectionSclavus@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryMacNiall@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankCollectionSclavus@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryMacNiall@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryMacNiall@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryMacNiall@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryMacNiall@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryMacNiall');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryMacNiall@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryStonehold@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryMacNiall@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryStonehold@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryStonehold@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryStonehold@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryStonehold@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryStonehold');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryStonehold@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryDryreach@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryStonehold@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumKrankDeliveryDryreach@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not done yet */, 1, 'LumKrankDeliveryDryreach@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryDryreach@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 13 /* QuestFailure: not taken either */, 1, 'KrankDeliveryDryreach@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryDryreach');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: taken, the next one */, 1, 'KrankDeliveryDryreach@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (28515, 12 /* QuestSuccess: done, the next one */, 1, 'LumKrankDeliveryDryreach@FromDeliveryWaiJhou');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'KrankDeliveryWaiJhou');
