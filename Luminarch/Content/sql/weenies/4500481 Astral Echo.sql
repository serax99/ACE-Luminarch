-- Luminarch: what the boss of a dungeon of the week leaves behind. Maelis Thorne (4500470) gives 113 Luminarch Coins for it. See Luminarch/WEEKLY-DUNGEONS.md. Made by creature-tools/weekly.py
DELETE FROM `weenie` WHERE `class_Id` = 4500481;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500481, 'lum4500481-astralecho', 1, '2027-01-02 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500481, 1, 128)
     , (4500481, 5, 5)
     , (4500481, 16, 1)
     , (4500481, 18, 0)
     , (4500481, 19, 0)
     , (4500481, 33, 1)
     , (4500481, 93, 1044)
     , (4500481, 114, 1);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500481, 22, True)
     , (4500481, 69, False);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500481, 1, 'Astral Echo')
     , (4500481, 15, 'It weighs nothing. Held to the ear, it says a name that nobody has used in a very long time.')
     , (4500481, 16, 'Maelis Thorne in the Marketplace collects these. She pays in Luminarch Coins, and it does not matter how old they are.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500481, 1, 33556926)
     , (4500481, 3, 536870932)
     , (4500481, 8, 100693036)
     , (4500481, 22, 872415275)
     , (4500481, 52, 100678655);
