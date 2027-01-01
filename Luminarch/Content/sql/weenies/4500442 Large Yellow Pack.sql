-- Luminarch: coin shop. A pack for 102 items. See Luminarch/COIN-SHOP.md
DELETE FROM `weenie` WHERE `class_Id` = 4500442;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500442, 'lum4500442-largeyellowpack', 21, '2027-01-01 00:00:00') /* Container */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500442, 1, 512)
     , (4500442, 3, 17)
     , (4500442, 5, 15)
     , (4500442, 6, 102)
     , (4500442, 7, 0)
     , (4500442, 8, 200)
     , (4500442, 9, 0)
     , (4500442, 16, 56)
     , (4500442, 19, 65)
     , (4500442, 93, 1044)
     , (4500442, 96, 2000);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500442, 22, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500442, 39, 1.75)
     , (4500442, 54, 0.5);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500442, 1, 'Large Yellow Pack')
     , (4500442, 16, 'A roomy pack that holds 102 items.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500442, 1, 33554769)
     , (4500442, 3, 536870932)
     , (4500442, 6, 67111919)
     , (4500442, 7, 268435867)
     , (4500442, 8, 100670385)
     , (4500442, 22, 872415275);
