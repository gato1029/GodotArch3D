shader_type spatial;
render_mode unshaded;
render_mode cull_back, depth_draw_opaque, diffuse_burley, specular_schlick_ggx;

uniform bool debug_mode = false;
uniform sampler2DArray mtexture_array : filter_nearest, source_color;

// 🔹 LAS 3 TEXTURAS DE DATOS DESDE C#
uniform sampler2D transform_texture : hint_default_white, filter_nearest;    // R=X, G=Y, B=Z, A=Escala
uniform sampler2D static_data_texture : hint_default_white, filter_nearest;  // R=AtlasX, G=AtlasY, B=Width, A=Height
uniform sampler2D flags_texture : hint_default_white, filter_nearest;        // R=MirrorX, G=MirrorY, B=IsVisible, A=LayerTexture
uniform int texture_width = 256;

// 🔹 TEXTURA DE RUIDO PARA PARCHES (asigna un NoiseTexture2D con seamless = true)
uniform sampler2D patch_noise : hint_default_white, repeat_enable, filter_linear;
uniform float patch_scale = 0.03;

// 🔹 VARIANTE A (más marcada)
uniform vec3 patch_a_color = vec3(0.45, 0.72, 0.38); // Verde más saturado/marcado
uniform float patch_a_threshold = 0.40;
uniform float patch_a_softness = 0.02;
uniform float patch_a_strength = 0.95;               // Casi al máximo

// 🔹 VARIANTE B (tono contrastante distinto)
uniform vec3 patch_b_color = vec3(0.95, 0.76, 0.42); // Más vibrante/cálido y menos apagado
uniform float patch_b_threshold = 0.44;
uniform float patch_b_softness = 0.02;
uniform float patch_b_strength = 0.90;

// Variables interpoladas hacia el fragment
varying float layerTexture;
varying vec3 instance_color;
varying float instance_alpha;
varying vec2 frame_offset;
varying vec2 frame_size;
varying float mirrorX;
varying float mirrorY;
varying float vis;
varying vec3 v_world_pos;

vec2 get_aspect_ratio(vec2 texture_size) {
    float base_size = 16.0;
    return texture_size / base_size;
}

void vertex() {
    instance_color = vec3(1.0, 1.0, 1.0);
    instance_alpha = 1.0;

    int id = INSTANCE_ID;
    ivec2 coord = ivec2(id % texture_width, id / texture_width);

    vec4 transform_data = texelFetch(transform_texture, coord, 0);
    vec3 world_pos = transform_data.xyz;
    float unit_scale = transform_data.a;

    vec4 static_data = texelFetch(static_data_texture, coord, 0);
    float x = static_data.r;
    float y = static_data.g;
    float anchoSubTexture = static_data.b;
    float altoSubTexture = static_data.a;

    vec4 flags_data = texelFetch(flags_texture, coord, 0);
    mirrorX = flags_data.r;
    mirrorY = flags_data.g;
    float is_visible = flags_data.b;
    layerTexture = flags_data.a;

    float final_scale = unit_scale * is_visible;
    vis = is_visible;

    float atlas_width  = 4096.0;
    float atlas_height = 4096.0;
    frame_offset = vec2(x / atlas_width, y / atlas_height);
    frame_size   = vec2(anchoSubTexture / atlas_width, altoSubTexture / atlas_height);

    vec2 scale = get_aspect_ratio(vec2(anchoSubTexture, altoSubTexture));
    VERTEX.xy *= scale * final_scale;
    VERTEX.xyz += world_pos;

    v_world_pos = VERTEX;
}

void fragment() {
    vec2 uv = UV;
    uv = mix(uv, 1.0 - uv, vec2(mirrorX, mirrorY));

    vec2 texCoord = uv * (frame_size * 0.98) + (frame_offset + frame_size * 0.01);
    vec3 texCoord3D = vec3(texCoord, layerTexture);
    vec4 texColor = texture(mtexture_array, texCoord3D);

    vec2 world_uv = v_world_pos.xy * patch_scale;
    float n_a = texture(patch_noise, world_uv).r;
    float n_b = texture(patch_noise, world_uv + vec2(37.2, 19.7)).r;

    float mask_a = smoothstep(patch_a_threshold - patch_a_softness, patch_a_threshold + patch_a_softness, n_a);
    float mask_b = smoothstep(patch_b_threshold - patch_b_softness, patch_b_threshold + patch_b_softness, n_b);

    // Evita que la Variante B tape por completo a la Variante A donde se cruzan
    mask_b *= (1.0 - mask_a);

    vec3 color_out = texColor.rgb;
   // Opción 1: Multiplicativo fuerte (conserva el detalle/textura del tile pero cambia mucho el tono)
    color_out = mix(color_out, texColor.rgb * patch_a_color, clamp(mask_a * patch_a_strength, 0.0, 1.0));
    color_out = mix(color_out, texColor.rgb * patch_b_color, clamp(mask_b * patch_b_strength, 0.0, 1.0));

    // Opción 2 (si aún lo ves suave): mezcla más directa hacia el color del parche
    // color_out = mix(color_out, patch_a_color, clamp(mask_a * patch_a_strength * 0.65, 0.0, 1.0));
    // color_out = mix(color_out, patch_b_color, clamp(mask_b * patch_b_strength * 0.65, 0.0, 1.0));

    ALPHA_SCISSOR_THRESHOLD = 0.5;
    ALBEDO = color_out * instance_color;
    ALPHA = texColor.a * instance_alpha;
}