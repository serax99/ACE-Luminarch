/* Luminarch: flags for the end of quests that ACE only pays for, without marking them as done. See quest-points.json, where they give points.
   They are added to what the NPC does when it also removes the flag of the task, so that ACE's changes to the rest of the NPC stay. */

DELETE FROM `weenie_properties_emote_action` WHERE `type` = 22 /* StampQuest */ AND `message` IN ('LumAdeptTestPassed', 'LumKnightTestPassed', 'LumMasterTestPassed', 'LumCoralGolemsKilled', 'LumPumpkinLordsKilled');
DELETE FROM `quest` WHERE `name` IN ('LumAdeptTestPassed', 'LumKnightTestPassed', 'LumMasterTestPassed', 'LumCoralGolemsKilled', 'LumPumpkinLordsKilled');

INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumAdeptTestPassed', 0, -1, 'Passed the test for the rank of Adept in a society', '2026-12-26 00:00:00')
     , ('LumKnightTestPassed', 0, -1, 'Passed the test for the rank of Knight in a society', '2026-12-26 00:00:00')
     , ('LumMasterTestPassed', 0, -1, 'Passed the test for the rank of Master in a society', '2026-12-26 00:00:00')
     , ('LumCoralGolemsKilled', 0, -1, 'Malrin paid for the Coral Golems', '2026-12-26 00:00:00')
     , ('LumPumpkinLordsKilled', 0, -1, 'The Majestic Pumpkin paid for the Pumpkin Lords', '2026-12-26 00:00:00');

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`)
SELECT a.`emote_Id`, (SELECT MAX(b.`order`) + 1 FROM `weenie_properties_emote_action` b WHERE b.`emote_Id` = a.`emote_Id`), 22 /* StampQuest */, 0, 1,
       CASE a.`message` WHEN 'OnAdeptTest' THEN 'LumAdeptTestPassed' WHEN 'OnKnightTest' THEN 'LumKnightTestPassed' WHEN 'OnMasterTest' THEN 'LumMasterTestPassed' WHEN 'coralgolemkillcount' THEN 'LumCoralGolemsKilled' ELSE 'LumPumpkinLordsKilled' END
FROM `weenie_properties_emote_action` a
WHERE a.`type` = 31 /* EraseQuest */ AND a.`message` IN ('OnAdeptTest', 'OnKnightTest', 'OnMasterTest', 'coralgolemkillcount', 'KillTask-PumpkinLord');
