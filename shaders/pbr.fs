#version 330 core
out vec4 FragColor;
in vec3 WorldPos;
in vec3 Normal;
in vec2 TexCoords;

uniform sampler2D albedoMap;
uniform sampler2D normalMap;
uniform sampler2D metallicMap;
uniform sampler2D roughnessMap;
uniform sampler2D aoMap;

// IBL (optional future)
uniform samplerCube irradianceMap;
uniform samplerCube prefilterMap;
uniform sampler2D brdfLUT;

uniform vec3 camPos;
uniform vec3 lightPosA;
uniform vec3 lightColorA;
uniform vec3 lightPosB;
uniform vec3 lightColorB;
uniform float time;

// ----------------------------------------------------------------------------
// Helpers
// ----------------------------------------------------------------------------

// Normal mapping (Tangent Space Not Provided → Use World Normal Blending)
vec3 getNormalFromMap()
{
    vec3 tangentNormal = texture(normalMap, TexCoords).xyz * 2.0 - 1.0;

    vec3 N = normalize(Normal);
    vec3 Q1 = dFdx(WorldPos);
    vec3 Q2 = dFdy(WorldPos);
    vec2 st1 = dFdx(TexCoords);
    vec2 st2 = dFdy(TexCoords);

    vec3 T = normalize(Q1 * st2.t - Q2 * st1.t);
    vec3 B = normalize(cross(N, T));

    mat3 TBN = mat3(T, B, N);
    return normalize(TBN * tangentNormal);
}

float DistributionGGX(vec3 N, vec3 H, float roughness) {
    float a = roughness * roughness;
    float a2 = a * a;
    float NdotH = max(dot(N, H), 0.0);
    float NdotH2 = NdotH * NdotH;

    float b = (NdotH2 * (a2 - 1.0) + 1.0);
    float denom = 3.14159265 * b * b;
    return a2 / max(denom, 0.000001);
}

float GeometrySchlickGGX(float NdotV, float roughness) {
    float r = roughness + 1.0;
    float k = (r * r) / 8.0;
    return NdotV / (NdotV * (1.0 - k) + k);
}

float GeometrySmith(vec3 N, vec3 V, vec3 L, float roughness) {
    float NdotV = max(dot(N, V), 0.0);
    float NdotL = max(dot(N, L), 0.0);
    return GeometrySchlickGGX(NdotV, roughness) *
           GeometrySchlickGGX(NdotL, roughness);
}

// Fresnel with roughness (better realism)
vec3 fresnelSchlickRoughness(float cosTheta, vec3 F0, float roughness)
{
    return F0 + (max(vec3(1.0 - roughness), F0) - F0)
           * pow(1.0 - cosTheta, 5.0);
}

// ----------------------------------------------------------------------------

void main()
{
    vec3 albedo = pow(texture(albedoMap, TexCoords).rgb, vec3(2.2));
    float metallic = texture(metallicMap, TexCoords).r;
    float roughness = texture(roughnessMap, TexCoords).r;
    float ao = texture(aoMap, TexCoords).r;

    // Normal from normal map
    vec3 N = getNormalFromMap();
    vec3 V = normalize(camPos - WorldPos);

    // Reflect dir for IBL
    vec3 R = reflect(-V, N);

    // F0
    vec3 F0 = mix(vec3(0.04), albedo, metallic);

    vec3 Lo = vec3(0.0);

    // Two lights
    for (int i = 0; i < 2; i++)
    {
        vec3 Lpos = (i == 0) ? lightPosA : lightPosB;
        vec3 Lcolor = (i == 0) ? lightColorA : lightColorB;

        // Example: dynamic flicker light
        float flicker = 0.7 + 0.3 * sin(time * (i==0?3.0:5.0));
        Lcolor *= flicker;

        vec3 L = normalize(Lpos - WorldPos);
        vec3 H = normalize(V + L);

        float distance = length(Lpos - WorldPos);
        float attenuation = 1.0 / (distance * distance);

        float NdotL = max(dot(N, L), 0.0);

        // Cook-Torrance BRDF
        float D = DistributionGGX(N, H, roughness);
        float G = GeometrySmith(N, V, L, roughness);
        vec3 F = fresnelSchlickRoughness(max(dot(H, V), 0.0), F0, roughness);

        vec3 numerator = D * G * F;
        float denom = max(4.0 * max(dot(N, V),0.0) * NdotL, 0.0001);
        vec3 specular = numerator / denom;

        // Energy conservation fix
        vec3 kS = F;
        vec3 kD = (1.0 - kS) * (1.0 - metallic);

        vec3 diffuse = albedo / 3.14159265;

        vec3 radiance = Lcolor * attenuation;

        Lo += (kD * diffuse + specular) * radiance * NdotL;
    }

    // Ambient (simple version, IBL not used)
    vec3 ambient = vec3(0.03) * albedo * ao;

    vec3 color = ambient + Lo;

    FragColor = vec4(color, 1.0);
}
