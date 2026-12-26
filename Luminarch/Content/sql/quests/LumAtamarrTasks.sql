/* Luminarch: Atamarr gives a character each of his four tasks once, in a random order. After that he picks any of them, as in ACE.
   This changes ACE's Atamarr in place, so that ACE's changes to the rest of him stay. LumAtamarr<task> is set when he pays for the task. */

DELETE FROM `quest` WHERE `name` = 'LumAtamarrIron';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumAtamarrIron', 0, 1, 'Atamarr paid for the task with the Iron Blade Warmaster', '2026-12-26 00:00:00');

DELETE FROM `quest` WHERE `name` = 'LumAtamarrCopper';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumAtamarrCopper', 0, 1, 'Atamarr paid for the task with the Copper Cog Craftsmaster', '2026-12-26 00:00:00');

DELETE FROM `quest` WHERE `name` = 'LumAtamarrBronze';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumAtamarrBronze', 0, 1, 'Atamarr paid for the task with the Bronze Gauntlet Knight-Commander', '2026-12-26 00:00:00');

DELETE FROM `quest` WHERE `name` = 'LumAtamarrSilver';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumAtamarrSilver', 0, 1, 'Atamarr paid for the task with the Silver Scope Spymaster', '2026-12-26 00:00:00');

/* what this file added before */
DELETE a FROM `weenie_properties_emote_action` a JOIN `weenie_properties_emote` e ON e.`id` = a.`emote_Id` WHERE e.`object_Id` = 42112 AND a.`type` = 22 /* StampQuest */ AND a.`message` LIKE 'LumAtamarr%';
DELETE FROM `weenie_properties_emote` WHERE `object_Id` = 42112 AND `quest` LIKE 'LumAtamarr%';

/* Iron: remember that he paid for it, and ask before he picks it */
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
SELECT `id`, 10, 22 /* StampQuest */, 0, 1, 'LumAtamarrIron' FROM `weenie_properties_emote` WHERE `object_Id` = 42112 AND `category` = 12 /* QuestSuccess */ AND `quest` = 'AtamarrIronDone@5';
UPDATE `weenie_properties_emote_action` a JOIN `weenie_properties_emote` e ON e.`id` = a.`emote_Id` SET a.`type` = 21 /* InqQuest */, a.`message` = 'LumAtamarrIron@FromIron'
WHERE e.`object_Id` = 42112 AND e.`category` = 32 /* GotoSet */ AND e.`quest` = 'AtamarrQuests' AND a.`message` = 'AtamarrIron';

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 13 /* QuestFailure: not done yet */, 1, 'LumAtamarrIron@FromIron');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 67 /* Goto */, 0, 1, 'AtamarrIron');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 12 /* QuestSuccess: done */, 1, 'LumAtamarrIron@FromIron');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumAtamarrCopper@FromIron');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 13 /* QuestFailure: not done yet */, 1, 'LumAtamarrCopper@FromIron');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 67 /* Goto */, 0, 1, 'AtamarrCopper');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 12 /* QuestSuccess: done */, 1, 'LumAtamarrCopper@FromIron');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumAtamarrBronze@FromIron');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 13 /* QuestFailure: not done yet */, 1, 'LumAtamarrBronze@FromIron');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 67 /* Goto */, 0, 1, 'AtamarrBronze');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 12 /* QuestSuccess: done */, 1, 'LumAtamarrBronze@FromIron');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumAtamarrSilver@FromIron');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 13 /* QuestFailure: not done yet */, 1, 'LumAtamarrSilver@FromIron');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 67 /* Goto */, 0, 1, 'AtamarrSilver');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 12 /* QuestSuccess: all are done */, 1, 'LumAtamarrSilver@FromIron');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 67 /* Goto */, 0, 1, 'AtamarrIron');

/* Copper: remember that he paid for it, and ask before he picks it */
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
SELECT `id`, 10, 22 /* StampQuest */, 0, 1, 'LumAtamarrCopper' FROM `weenie_properties_emote` WHERE `object_Id` = 42112 AND `category` = 12 /* QuestSuccess */ AND `quest` = 'AtamarrCopperDone@5';
UPDATE `weenie_properties_emote_action` a JOIN `weenie_properties_emote` e ON e.`id` = a.`emote_Id` SET a.`type` = 21 /* InqQuest */, a.`message` = 'LumAtamarrCopper@FromCopper'
WHERE e.`object_Id` = 42112 AND e.`category` = 32 /* GotoSet */ AND e.`quest` = 'AtamarrQuests' AND a.`message` = 'AtamarrCopper';

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 13 /* QuestFailure: not done yet */, 1, 'LumAtamarrCopper@FromCopper');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 67 /* Goto */, 0, 1, 'AtamarrCopper');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 12 /* QuestSuccess: done */, 1, 'LumAtamarrCopper@FromCopper');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumAtamarrBronze@FromCopper');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 13 /* QuestFailure: not done yet */, 1, 'LumAtamarrBronze@FromCopper');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 67 /* Goto */, 0, 1, 'AtamarrBronze');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 12 /* QuestSuccess: done */, 1, 'LumAtamarrBronze@FromCopper');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumAtamarrSilver@FromCopper');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 13 /* QuestFailure: not done yet */, 1, 'LumAtamarrSilver@FromCopper');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 67 /* Goto */, 0, 1, 'AtamarrSilver');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 12 /* QuestSuccess: done */, 1, 'LumAtamarrSilver@FromCopper');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumAtamarrIron@FromCopper');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 13 /* QuestFailure: not done yet */, 1, 'LumAtamarrIron@FromCopper');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 67 /* Goto */, 0, 1, 'AtamarrIron');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 12 /* QuestSuccess: all are done */, 1, 'LumAtamarrIron@FromCopper');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 67 /* Goto */, 0, 1, 'AtamarrCopper');

/* Bronze: remember that he paid for it, and ask before he picks it */
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
SELECT `id`, 10, 22 /* StampQuest */, 0, 1, 'LumAtamarrBronze' FROM `weenie_properties_emote` WHERE `object_Id` = 42112 AND `category` = 12 /* QuestSuccess */ AND `quest` = 'AtamarrBronzeDone@5';
UPDATE `weenie_properties_emote_action` a JOIN `weenie_properties_emote` e ON e.`id` = a.`emote_Id` SET a.`type` = 21 /* InqQuest */, a.`message` = 'LumAtamarrBronze@FromBronze'
WHERE e.`object_Id` = 42112 AND e.`category` = 32 /* GotoSet */ AND e.`quest` = 'AtamarrQuests' AND a.`message` = 'AtamarrBronze';

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 13 /* QuestFailure: not done yet */, 1, 'LumAtamarrBronze@FromBronze');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 67 /* Goto */, 0, 1, 'AtamarrBronze');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 12 /* QuestSuccess: done */, 1, 'LumAtamarrBronze@FromBronze');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumAtamarrSilver@FromBronze');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 13 /* QuestFailure: not done yet */, 1, 'LumAtamarrSilver@FromBronze');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 67 /* Goto */, 0, 1, 'AtamarrSilver');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 12 /* QuestSuccess: done */, 1, 'LumAtamarrSilver@FromBronze');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumAtamarrIron@FromBronze');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 13 /* QuestFailure: not done yet */, 1, 'LumAtamarrIron@FromBronze');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 67 /* Goto */, 0, 1, 'AtamarrIron');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 12 /* QuestSuccess: done */, 1, 'LumAtamarrIron@FromBronze');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumAtamarrCopper@FromBronze');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 13 /* QuestFailure: not done yet */, 1, 'LumAtamarrCopper@FromBronze');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 67 /* Goto */, 0, 1, 'AtamarrCopper');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 12 /* QuestSuccess: all are done */, 1, 'LumAtamarrCopper@FromBronze');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 67 /* Goto */, 0, 1, 'AtamarrBronze');

/* Silver: remember that he paid for it, and ask before he picks it */
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
SELECT `id`, 10, 22 /* StampQuest */, 0, 1, 'LumAtamarrSilver' FROM `weenie_properties_emote` WHERE `object_Id` = 42112 AND `category` = 12 /* QuestSuccess */ AND `quest` = 'AtamarrSilverDone@5';
UPDATE `weenie_properties_emote_action` a JOIN `weenie_properties_emote` e ON e.`id` = a.`emote_Id` SET a.`type` = 21 /* InqQuest */, a.`message` = 'LumAtamarrSilver@FromSilver'
WHERE e.`object_Id` = 42112 AND e.`category` = 32 /* GotoSet */ AND e.`quest` = 'AtamarrQuests' AND a.`message` = 'AtamarrSilver';

INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 13 /* QuestFailure: not done yet */, 1, 'LumAtamarrSilver@FromSilver');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 67 /* Goto */, 0, 1, 'AtamarrSilver');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 12 /* QuestSuccess: done */, 1, 'LumAtamarrSilver@FromSilver');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumAtamarrIron@FromSilver');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 13 /* QuestFailure: not done yet */, 1, 'LumAtamarrIron@FromSilver');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 67 /* Goto */, 0, 1, 'AtamarrIron');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 12 /* QuestSuccess: done */, 1, 'LumAtamarrIron@FromSilver');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumAtamarrCopper@FromSilver');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 13 /* QuestFailure: not done yet */, 1, 'LumAtamarrCopper@FromSilver');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 67 /* Goto */, 0, 1, 'AtamarrCopper');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 12 /* QuestSuccess: done */, 1, 'LumAtamarrCopper@FromSilver');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 21 /* InqQuest */, 0, 1, 'LumAtamarrBronze@FromSilver');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 13 /* QuestFailure: not done yet */, 1, 'LumAtamarrBronze@FromSilver');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 67 /* Goto */, 0, 1, 'AtamarrBronze');
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `quest`) VALUES (42112, 12 /* QuestSuccess: all are done */, 1, 'LumAtamarrBronze@FromSilver');
INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`) VALUES (LAST_INSERT_ID(), 0, 67 /* Goto */, 0, 1, 'AtamarrSilver');
