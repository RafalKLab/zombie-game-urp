# wszystkie czesci ludzi w jednym pliku, w ukladzie swiata, z wagami
import bpy,mathutils
bpy.ops.wm.read_factory_settings(use_empty=True); L='D:/UNITY/_low_work/'; keep=None
for f,pre in(('HeroKit_Male','M_'),('HeroKit_MaleClothes','M_'),('HeroKit_Female','F_')):
    old=set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=L+f+'.fbx')
    for o in set(bpy.data.objects)-old:
        if o.type=='MESH':
            o.data.transform(o.matrix_world); o.parent=None; o.matrix_world=mathutils.Matrix(); o.modifiers.clear(); o.name=pre+o.name.split('.')[0]; o.data.name=o.name
        else: arm=o
    bpy.data.objects.remove(arm)
bpy.ops.wm.save_as_mainfile(filepath='D:/UNITY/_zkit/kits.blend'); print('KITS',len(bpy.data.objects))
