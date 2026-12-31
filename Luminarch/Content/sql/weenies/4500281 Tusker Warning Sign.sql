-- Luminarch: warns players on the way to our Tusker dungeons. Made by creature-tools/overworld.py
DELETE FROM `weenie` WHERE `class_Id` = 4500281;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500281, 'lum4500281-tuskerwarningsign', 1, '2026-12-30 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500281, 1, 128)
     , (4500281, 5, 9000)
     , (4500281, 8, 1800)
     , (4500281, 16, 1)
     , (4500281, 19, 125)
     , (4500281, 93, 1048);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500281, 1, True)
     , (4500281, 12, True)
     , (4500281, 13, False)
     , (4500281, 22, False);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500281, 1, 'Danger: Beyond the Tuskers')
     , (4500281, 16, 'Beyond this sign live the great Tuskers, from level 300 on the nearest island to level 850 on the farthest. Only the strongest adventurers should go on. The way to the Tusker Lacuna, west on the middle island, is still safe from them.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500281, 1, 33555088)
     , (4500281, 8, 100668115);
