-- Luminarch: warns players on the way to our Olthoi dungeons. Made by creature-tools/overworld.py
DELETE FROM `weenie` WHERE `class_Id` = 4500282;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500282, 'lum4500282-olthoiwarningsign', 1, '2026-12-30 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500282, 1, 128)
     , (4500282, 5, 9000)
     , (4500282, 8, 1800)
     , (4500282, 16, 1)
     , (4500282, 19, 125)
     , (4500282, 93, 1048);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500282, 1, True)
     , (4500282, 12, True)
     , (4500282, 13, False)
     , (4500282, 22, False);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500282, 1, 'Danger: Beyond the Olthoi')
     , (4500282, 16, 'West of here live the great Olthoi, from level 325 in the north to level 850 in the southwest. Only the strongest adventurers should go there. The way north along the river is still safe from them.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500282, 1, 33555088)
     , (4500282, 8, 100668115);
