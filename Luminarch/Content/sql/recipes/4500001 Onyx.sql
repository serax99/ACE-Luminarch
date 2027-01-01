-- Luminarch: tinkering. Onyx imbues a weapon with Nether Rending. The same as recipe 4436, Aquamarine. See Luminarch/TINKERING.md
DELETE FROM `recipe` WHERE `id` = 4500001;

INSERT INTO `recipe` (`id`, `unknown_1`, `skill`, `difficulty`, `salvage_Type`, `success_W_C_I_D`, `success_Amount`, `success_Message`, `fail_W_C_I_D`, `fail_Amount`, `fail_Message`, `success_Destroy_Source_Chance`, `success_Destroy_Source_Amount`, `success_Destroy_Source_Message`, `success_Destroy_Target_Chance`, `success_Destroy_Target_Amount`, `success_Destroy_Target_Message`, `fail_Destroy_Source_Chance`, `fail_Destroy_Source_Amount`, `fail_Destroy_Source_Message`, `fail_Destroy_Target_Chance`, `fail_Destroy_Target_Amount`, `fail_Destroy_Target_Message`, `data_Id`, `last_Modified`)
VALUES (4500001, 0, 28 /* WeaponTinkering */, 0, 2, 0, 0, 'You apply the onyx.', 0, 0, 'You apply the onyx, but in the process you destroy the target.', 1, 1, NULL, 0, 0, NULL, 1, 1, NULL, 1, 1, NULL, 0, '2027-01-01 00:00:00');

INSERT INTO `recipe_requirements_int` (`recipe_Id`, `index`, `stat`, `value`, `enum`, `message`)
VALUES (4500001, 0, 105, 1, 2, 'The target item cannot be tinkered!')
     , (4500001, 0, 171, 10, 3, 'The target item has been tinkered too many times already!')
     , (4500001, 0, 179, 1, 3, 'The target item has been imbued already!')
     , (4500001, 1, 92, 100, 2, 'The material is not complete!');

INSERT INTO `recipe_mod` (`recipe_Id`, `executes_On_Success`, `health`, `stamina`, `mana`, `unknown_7`, `data_Id`, `unknown_9`, `instance_Id`)
VALUES (4500001, True, 0, 0, 0, False, 939585537 /* 0x3800F001 */, 0, 0)
     , (4500001, True, 0, 0, 0, False, 0, 0, 0);

INSERT INTO `recipe_mods_d_i_d` (`recipe_Mod_Id`, `index`, `stat`, `value`, `enum`, `source`)
SELECT `id`, 0, 52 /* IconUnderlay */, 100676440 /* 0x06003358, the one of Critical Strike */, 1, 1 FROM `recipe_mod` WHERE `recipe_Id` = 4500001 AND `data_Id` = 939585537;
