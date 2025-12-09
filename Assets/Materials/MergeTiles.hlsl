#ifndef MERGETILES
#define MERGETILES

void MergeTiles_float(float4 tex_coord, float3 tex1_color, float3 tex2_color,
	float3 tex1_normal, float3 tex2_normal,
	out float3 output_color, out float3 output_normal)
{
	if(tex_coord.x < 0.5)
	{
		output_color = tex1_color;
		output_normal = tex1_normal;
	}
	else
	{
		output_color = tex2_color;
		output_normal = tex2_normal;
	}
}

#endif