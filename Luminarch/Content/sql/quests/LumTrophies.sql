/* Luminarch: the trophies of our Tusker and Olthoi dungeons. Brighteyes takes the tusks and Behdo Yii the pincers, next to the original ones.
   See CREATURES.md. Made by creature-tools/dungeons.py */

DELETE FROM `weenie_properties_emote` WHERE `object_Id` IN (10842, 22642) AND `weenie_Class_Id` BETWEEN 4500200 AND 4500219;

DELETE FROM `quest` WHERE `name` = 'LumGlimmeringTuskPickUp';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumGlimmeringTuskPickUp', 72000, -1, 'You have taken a Glimmering Tusker Tusk.', '2026-12-30 00:00:00');

DELETE FROM `quest` WHERE `name` = 'LumKindledPincerPickUp';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumKindledPincerPickUp', 72000, -1, 'You have taken a Kindled Olthoi Pincer.', '2026-12-30 00:00:00');

DELETE FROM `quest` WHERE `name` = 'LumGleamingTuskPickUp';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumGleamingTuskPickUp', 72000, -1, 'You have taken a Gleaming Tusker Tusk.', '2026-12-30 00:00:00');

DELETE FROM `quest` WHERE `name` = 'LumBlazingPincerPickUp';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumBlazingPincerPickUp', 72000, -1, 'You have taken a Blazing Olthoi Pincer.', '2026-12-30 00:00:00');

DELETE FROM `quest` WHERE `name` = 'LumSearingTuskPickUp';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumSearingTuskPickUp', 72000, -1, 'You have taken a Searing Tusker Tusk.', '2026-12-30 00:00:00');

DELETE FROM `quest` WHERE `name` = 'LumIncandescentPincerPickUp';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumIncandescentPincerPickUp', 72000, -1, 'You have taken an Incandescent Olthoi Pincer.', '2026-12-30 00:00:00');

DELETE FROM `quest` WHERE `name` = 'LumSunforgedTuskPickUp';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumSunforgedTuskPickUp', 72000, -1, 'You have taken a Sunforged Tusker Tusk.', '2026-12-30 00:00:00');

DELETE FROM `quest` WHERE `name` = 'LumStarbornPincerPickUp';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumStarbornPincerPickUp', 72000, -1, 'You have taken a Starborn Olthoi Pincer.', '2026-12-30 00:00:00');

DELETE FROM `quest` WHERE `name` = 'LumAstralTuskPickUp';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumAstralTuskPickUp', 72000, -1, 'You have taken an Astral Tusker Tusk.', '2026-12-30 00:00:00');

DELETE FROM `quest` WHERE `name` = 'LumResplendentPincerPickUp';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumResplendentPincerPickUp', 72000, -1, 'You have taken a Resplendent Olthoi Pincer.', '2026-12-30 00:00:00');

DELETE FROM `quest` WHERE `name` = 'LumResplendentTuskPickUp';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumResplendentTuskPickUp', 72000, -1, 'You have taken a Resplendent Tusker Tusk.', '2026-12-30 00:00:00');

-- Glimmering Tusker Tusk to Brighteyes, the Tailor
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (22642, 6, 1, 4500201);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `amount`, `amount_64`, `hero_X_P_64`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 12, 0, 1, NULL, NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 1, 10, 0, 1, 'Excellent work! I have never seen a tusk like this one. The resistance is proud of you.', NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 2, 2, 0, 1, NULL, NULL, 75000000, 0, NULL, NULL)
     , (@parent_id, 3, 113, 0, 1, NULL, NULL, 875000, NULL, NULL, NULL)
     , (@parent_id, 4, 3, 0, 1, NULL, NULL, NULL, NULL, 4500100, 5)
     , (@parent_id, 5, 10, 1, 1, 'Take these coins, and keep the pressure on them.', NULL, NULL, NULL, NULL, NULL);

-- Kindled Olthoi Pincer to Behdo Yii
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (10842, 1, 1, 4500202);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `amount`, `amount_64`, `hero_X_P_64`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 74, 0, 1, NULL, NULL, NULL, NULL, 4500202, 1)
     , (@parent_id, 1, 12, 0, 1, NULL, NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 2, 10, 0, 1, 'Remarkable! No researcher has ever held a pincer like this one, and you brought it to me in one piece.', NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 3, 2, 0, 1, NULL, NULL, 95000000, 0, NULL, NULL)
     , (@parent_id, 4, 113, 0, 1, NULL, NULL, 2000000, NULL, NULL, NULL)
     , (@parent_id, 5, 3, 0, 1, NULL, NULL, NULL, NULL, 4500100, 5)
     , (@parent_id, 6, 10, 1, 1, 'Please take these coins. I would gladly study another.', NULL, NULL, NULL, NULL, NULL);

-- Gleaming Tusker Tusk to Brighteyes, the Tailor
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (22642, 6, 1, 4500203);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `amount`, `amount_64`, `hero_X_P_64`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 12, 0, 1, NULL, NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 1, 10, 0, 1, 'Excellent work! I have never seen a tusk like this one. The resistance is proud of you.', NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 2, 2, 0, 1, NULL, NULL, 117500000, 0, NULL, NULL)
     , (@parent_id, 3, 113, 0, 1, NULL, NULL, 6250000, NULL, NULL, NULL)
     , (@parent_id, 4, 3, 0, 1, NULL, NULL, NULL, NULL, 4500100, 6)
     , (@parent_id, 5, 10, 1, 1, 'Take these coins, and keep the pressure on them.', NULL, NULL, NULL, NULL, NULL);

-- Blazing Olthoi Pincer to Behdo Yii
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (10842, 1, 1, 4500204);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `amount`, `amount_64`, `hero_X_P_64`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 74, 0, 1, NULL, NULL, NULL, NULL, 4500204, 1)
     , (@parent_id, 1, 12, 0, 1, NULL, NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 2, 10, 0, 1, 'Remarkable! No researcher has ever held a pincer like this one, and you brought it to me in one piece.', NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 3, 2, 0, 1, NULL, NULL, 147500000, 0, NULL, NULL)
     , (@parent_id, 4, 113, 0, 1, NULL, NULL, 7500000, NULL, NULL, NULL)
     , (@parent_id, 5, 3, 0, 1, NULL, NULL, NULL, NULL, 4500100, 6)
     , (@parent_id, 6, 10, 1, 1, 'Please take these coins. I would gladly study another.', NULL, NULL, NULL, NULL, NULL);

-- Searing Tusker Tusk to Brighteyes, the Tailor
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (22642, 6, 1, 4500205);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `amount`, `amount_64`, `hero_X_P_64`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 12, 0, 1, NULL, NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 1, 10, 0, 1, 'Excellent work! I have never seen a tusk like this one. The resistance is proud of you.', NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 2, 2, 0, 1, NULL, NULL, 182500000, 0, NULL, NULL)
     , (@parent_id, 3, 113, 0, 1, NULL, NULL, 13750000, NULL, NULL, NULL)
     , (@parent_id, 4, 3, 0, 1, NULL, NULL, NULL, NULL, 4500100, 7)
     , (@parent_id, 5, 10, 1, 1, 'Take these coins, and keep the pressure on them.', NULL, NULL, NULL, NULL, NULL);

-- Incandescent Olthoi Pincer to Behdo Yii
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (10842, 1, 1, 4500206);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `amount`, `amount_64`, `hero_X_P_64`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 74, 0, 1, NULL, NULL, NULL, NULL, 4500206, 1)
     , (@parent_id, 1, 12, 0, 1, NULL, NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 2, 10, 0, 1, 'Remarkable! No researcher has ever held a pincer like this one, and you brought it to me in one piece.', NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 3, 2, 0, 1, NULL, NULL, 230000000, 0, NULL, NULL)
     , (@parent_id, 4, 113, 0, 1, NULL, NULL, 25000000, NULL, NULL, NULL)
     , (@parent_id, 5, 3, 0, 1, NULL, NULL, NULL, NULL, 4500100, 7)
     , (@parent_id, 6, 10, 1, 1, 'Please take these coins. I would gladly study another.', NULL, NULL, NULL, NULL, NULL);

-- Sunforged Tusker Tusk to Brighteyes, the Tailor
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (22642, 6, 1, 4500207);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `amount`, `amount_64`, `hero_X_P_64`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 12, 0, 1, NULL, NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 1, 10, 0, 1, 'Excellent work! I have never seen a tusk like this one. The resistance is proud of you.', NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 2, 2, 0, 1, NULL, NULL, 275000000, 0, NULL, NULL)
     , (@parent_id, 3, 113, 0, 1, NULL, NULL, 30000000, NULL, NULL, NULL)
     , (@parent_id, 4, 3, 0, 1, NULL, NULL, NULL, NULL, 4500100, 8)
     , (@parent_id, 5, 10, 1, 1, 'Take these coins, and keep the pressure on them.', NULL, NULL, NULL, NULL, NULL);

-- Starborn Olthoi Pincer to Behdo Yii
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (10842, 1, 1, 4500208);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `amount`, `amount_64`, `hero_X_P_64`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 74, 0, 1, NULL, NULL, NULL, NULL, 4500208, 1)
     , (@parent_id, 1, 12, 0, 1, NULL, NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 2, 10, 0, 1, 'Remarkable! No researcher has ever held a pincer like this one, and you brought it to me in one piece.', NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 3, 2, 0, 1, NULL, NULL, 350000000, 0, NULL, NULL)
     , (@parent_id, 4, 113, 0, 1, NULL, NULL, 42500000, NULL, NULL, NULL)
     , (@parent_id, 5, 3, 0, 1, NULL, NULL, NULL, NULL, 4500100, 8)
     , (@parent_id, 6, 10, 1, 1, 'Please take these coins. I would gladly study another.', NULL, NULL, NULL, NULL, NULL);

-- Astral Tusker Tusk to Brighteyes, the Tailor
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (22642, 6, 1, 4500209);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `amount`, `amount_64`, `hero_X_P_64`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 12, 0, 1, NULL, NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 1, 10, 0, 1, 'Excellent work! I have never seen a tusk like this one. The resistance is proud of you.', NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 2, 2, 0, 1, NULL, NULL, 450000000, 0, NULL, NULL)
     , (@parent_id, 3, 113, 0, 1, NULL, NULL, 55000000, NULL, NULL, NULL)
     , (@parent_id, 4, 3, 0, 1, NULL, NULL, NULL, NULL, 4500100, 9)
     , (@parent_id, 5, 10, 1, 1, 'Take these coins, and keep the pressure on them.', NULL, NULL, NULL, NULL, NULL);

-- Resplendent Olthoi Pincer to Behdo Yii
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (10842, 1, 1, 4500210);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `amount`, `amount_64`, `hero_X_P_64`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 74, 0, 1, NULL, NULL, NULL, NULL, 4500210, 1)
     , (@parent_id, 1, 12, 0, 1, NULL, NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 2, 10, 0, 1, 'Remarkable! No researcher has ever held a pincer like this one, and you brought it to me in one piece.', NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 3, 2, 0, 1, NULL, NULL, 550000000, 0, NULL, NULL)
     , (@parent_id, 4, 113, 0, 1, NULL, NULL, 70000000, NULL, NULL, NULL)
     , (@parent_id, 5, 3, 0, 1, NULL, NULL, NULL, NULL, 4500100, 10)
     , (@parent_id, 6, 10, 1, 1, 'Please take these coins. I would gladly study another.', NULL, NULL, NULL, NULL, NULL);

-- Resplendent Tusker Tusk to Brighteyes, the Tailor
INSERT INTO `weenie_properties_emote` (`object_Id`, `category`, `probability`, `weenie_Class_Id`)
VALUES (22642, 6, 1, 4500211);

SET @parent_id = LAST_INSERT_ID();

INSERT INTO `weenie_properties_emote_action` (`emote_Id`, `order`, `type`, `delay`, `extent`, `message`, `amount`, `amount_64`, `hero_X_P_64`, `weenie_Class_Id`, `stack_Size`)
VALUES (@parent_id, 0, 12, 0, 1, NULL, NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 1, 10, 0, 1, 'Excellent work! I have never seen a tusk like this one. The resistance is proud of you.', NULL, NULL, NULL, NULL, NULL)
     , (@parent_id, 2, 2, 0, 1, NULL, NULL, 550000000, 0, NULL, NULL)
     , (@parent_id, 3, 113, 0, 1, NULL, NULL, 70000000, NULL, NULL, NULL)
     , (@parent_id, 4, 3, 0, 1, NULL, NULL, NULL, NULL, 4500100, 10)
     , (@parent_id, 5, 10, 1, 1, 'Take these coins, and keep the pressure on them.', NULL, NULL, NULL, NULL, NULL);
