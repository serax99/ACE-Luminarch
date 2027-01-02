-- Luminarch: what the boss of a dungeon of the week leaves behind. Maelis Thorne (4500470) gives 120 Luminarch Coins for it. See Luminarch/WEEKLY-DUNGEONS.md. Made by creature-tools/weekly.py
DELETE FROM `weenie` WHERE `class_Id` = 4500482;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500482, 'lum4500482-resplendentecho', 1, '2027-01-02 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500482, 1, 128)
     , (4500482, 5, 5)
     , (4500482, 16, 1)
     , (4500482, 18, 0)
     , (4500482, 19, 0)
     , (4500482, 33, 1)
     , (4500482, 93, 1044)
     , (4500482, 114, 1);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500482, 22, True)
     , (4500482, 69, False);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500482, 1, 'Resplendent Echo')
     , (4500482, 15, 'It weighs nothing. Held to the ear, it says a name that nobody has used in a very long time.')
     , (4500482, 16, 'Maelis Thorne in the Marketplace collects these. She pays in Luminarch Coins, and it does not matter how old they are.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500482, 1, 33556926)
     , (4500482, 3, 536870932)
     , (4500482, 8, 100693036)
     , (4500482, 22, 872415275)
     , (4500482, 52, 100670214);
