#version 330 core
out vec4 FragColor;

in vec2 TexCoords;

uniform sampler2D texture_diffuse1; // se usar struct Material no shader, use material.texture_diffuse1
uniform bool hasTexture;
uniform vec3 materialColor;

void main()
{
    if (hasTexture)
        FragColor = texture(texture_diffuse1, TexCoords);
    else
        FragColor = vec4(materialColor, 1.0);
}