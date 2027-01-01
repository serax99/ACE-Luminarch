-- Luminarch: milestone rewards. Takes its owner to the Marketplace, as often as they like. Property 45004 says where. See Luminarch/ACHIEVEMENTS.md
DELETE FROM `weenie` WHERE `class_Id` = 4500128;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500128, 'lum4500128-marketplacegem', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500128, 1, 2048)
     , (4500128, 3, 82)
     , (4500128, 5, 10)
     , (4500128, 8, 10)
     , (4500128, 16, 8)
     , (4500128, 18, 1)
     , (4500128, 19, 0)
     , (4500128, 33, 1)
     , (4500128, 93, 1044)
     , (4500128, 94, 16)
     , (4500128, 114, 1)
     , (4500128, 280, 450);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500128, 22, True)
     , (4500128, 63, True)
     , (4500128, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500128, 76, 0.5)
     , (4500128, 167, 30);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500128, 1, 'Marketplace Sending Gem')
     , (4500128, 14, 'Double click on this gem to go to the Marketplace. It is never used up.')
     , (4500128, 16, 'A gem for those who have come far. It hums softly, as if it knew the way.')
     , (4500128, 45004, 'marketplace');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500128, 1, 33556769)
     , (4500128, 3, 536870932)
     , (4500128, 6, 67111919)
     , (4500128, 8, 100676422)
     , (4500128, 22, 872415275);
