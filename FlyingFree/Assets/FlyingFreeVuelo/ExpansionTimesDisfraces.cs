using System;
using UnityEngine;
using C=AcabadoCalle;

internal sealed partial class ExpansionNY
{
    void ArtistaTimes(Vector3 punto,float giro,int tipo)
    {
        string nombre=tipo==0?"Artista callejero · Spider-Man":tipo==1?
            "Artista callejero · Bob Esponja":"Artista callejero · Bumblebee";
        Transform nodo=ArteDelVuelo.Nodo(raiz,nombre,punto);
        nodo.localRotation=Quaternion.Euler(0,giro,0);
        var g=new GeometriaCalle(nodo,acabados.Length);
        Material[] paleta=(Material[])acabados.Clone();
        void Tinte(C i,Color color,float brillo)
        {
            var material=new Material(acabados[(int)i]) {name=nombre+" · "+i,color=color,mainTexture=null};
            material.SetFloat("_Glossiness",brillo);
            paleta[(int)i]=material;
            materialesDelDistrito.Add(material);
        }
        if(tipo==0)
        {
            Tinte(C.Rojo,new Color(.76f,.038f,.105f),.34f);
            Tinte(C.Azul,new Color(.057f,.132f,.32f),.24f);
            Tinte(C.AceroClaro,new Color(.24f,.27f,.32f),.31f);
            HombreArana();
        }
        else if(tipo==1)
        {
            Tinte(C.Amarillo,new Color(1f,.79f,.10f),.18f);
            Tinte(C.Hoja,new Color(.73f,.52f,.054f),.11f);
            Tinte(C.Madera,new Color(.43f,.233f,.114f),.20f);
            Bob();
        }
        else
        {
            Tinte(C.Amarillo,new Color(1f,.61f,.038f),.53f);
            Tinte(C.Oxido,new Color(.65f,.34f,.060f),.36f);
            Tinte(C.AceroTren,new Color(.18f,.22f,.24f),.45f);
            Tinte(C.CristalClaro,new Color(.30f,.74f,1f),.63f);
            Abejorro();
        }
        mallas.Add(g.Terminar(paleta));
        movimientos.Add(new Movimiento {nodo=nodo,anterior=punto,recorrido=_=>punto,cajas=Array.Empty<Bounds>(),
            orientar=tiempo=>nodo.localRotation=Quaternion.Euler(0,giro+Mathf.Sin(tiempo*.72f+tipo)*12f,0)});

        void HombreArana()
        {
            Huso(C.Azul,new(0,.66f,0),new(.032f,1.35f,.078f),.222f,.182f,.118f,.137f,.82f);
            Huso(C.Rojo,new(.034f,.94f,.066f),new(.060f,1.405f,.081f),.224f,.191f,.106f,.139f,.80f);
            Huso(C.Rojo,new(.062f,1.32f,.11f),new(.063f,1.63f,.146f),.090f,.116f,.078f,.105f);
            Vector3 cabeza=new(.070f,1.599f,.175f);
            Ovalo(C.Rojo,cabeza,new Vector3(.133f,.188f,.14f),14,9);
            Vector3[] botines={new(-.40f,.127f,.308f),new(.35f,.098f,-.235f)};
            Vector3[] rodillas={new(-.358f,.455f,.487f),new(.269f,.358f,-.12f)};
            Vector3 nudillo=new(.55f,1.27f,.43f);
            for(int i=0;i<2;i++)
            {
                int lado=i==0?-1:1;
                Vector3 cadera=new(lado*.126f,.751f,-.015f);
                Huso(C.Azul,cadera,rodillas[i],.104f,.084f,.09f,.074f,1.16f);
                Huso(C.Rojo,rodillas[i],botines[i],.080f,.057f,.062f,.059f,1.19f);
                Ovalo(C.Rojo,botines[i]+new Vector3(0,-.061f,.063f),new Vector3(.083f,.073f,.147f));
                Vector3 hombro=new(.032f+lado*.19f,1.34f,.083f);
                Vector3 codo=i==0?new(-.28f,1.026f,.20f):new(.37f,1.195f,.242f);
                Vector3 mano=i==0?new(-.38f,.76f,.39f):nudillo;
                Huso(C.Azul,hombro,codo,.098f,.061f,.058f,.049f,1.08f);
                Huso(C.Rojo,codo,mano,.069f,.071f,.043f,.042f,1.06f);
                Ovalo(C.Rojo,mano,new Vector3(.056f,.062f,.069f));
                Vector3 eje=(mano-codo).normalized;
                for(int dedo=0;dedo<4;dedo++)
                {
                    Vector3 salida=mano+Vector3.up*(dedo-1.6f)*.023f+eje*.020f;
                    Vector3 punta=salida+eje*((i==1&&(dedo==0||dedo==3))?.091f:.047f);
                    Huso(C.Rojo,salida,punta,.014f,.014f,.011f,.010f);
                }
                MarcoDelOjo(lado);
            }
            Vector3 frente=new(.042f,1.232f,.223f);
            Ovalo(C.Carbon,frente,new Vector3(.037f,.068f,.012f),8,5);
            for(int lado=-1;lado<=1;lado+=2)
            for(int p=0;p<4;p++)
            {
                float y=1.221f+(p-1)*.025f;
                g.Barra(C.Carbon,new Vector3(.044f+lado*.022f,y,.225f),new Vector3(.044f+lado*.080f,y+(p-1.5f)*.021f,.216f),.013f,.011f);
            }
            for(int i=0;i<8;i++)
            {
                float lon=i*Mathf.PI/4f;
                for(int j=0;j<7;j++)
                    g.Barra(C.AceroClaro,Mascara(lon,j/7f),Mascara(lon,(j+1)/7f),.009f,.009f);
            }
            for(int fila=1;fila<7;fila++)
            for(int i=0;i<16;i++)
            {
                float lon=i*Mathf.PI/8f;
                float lat=(fila+.13f*Mathf.Cos(i*Mathf.PI*.5f))/7f;
                float lat2=(fila+.13f*Mathf.Cos((i+1)*Mathf.PI*.5f))/7f;
                g.Barra(C.AceroClaro,Mascara(lon,lat),Mascara(lon+Mathf.PI/8f,lat2),.007f,.007f);
            }
            Vector3 Mascara(float lon,float t)
            {
                float lat=(t-.5f)*2.97f;
                return cabeza+new Vector3(Mathf.Cos(lon)*Mathf.Cos(lat)*.137f,
                    Mathf.Sin(lat)*.191f,Mathf.Sin(lon)*Mathf.Cos(lat)*.143f);
            }
            void MarcoDelOjo(int lado)
            {
                Vector3 p=cabeza+new Vector3(lado*.026f,-.026f,.142f);
                Vector3 q=cabeza+new Vector3(lado*.114f,.057f,.094f);
                Vector3 r=cabeza+new Vector3(lado*.096f,-.049f,.119f);
                g.Faceta(C.Carbon,p-Vector3.up*.015f,q+Vector3.up*.018f,r-Vector3.up*.013f);
                g.Faceta(C.Carbon,r-Vector3.up*.013f,q+Vector3.up*.018f,p-Vector3.up*.015f);
                Vector3 m=(p+q+r)/3f;
                for(int s=-1;s<=1;s+=2)
                    if(s>0) g.Faceta(C.Crema,Vector3.Lerp(m,p,.77f)+Vector3.forward*.006f,
                        Vector3.Lerp(m,q,.77f)+Vector3.forward*.006f,Vector3.Lerp(m,r,.77f)+Vector3.forward*.006f);
                    else g.Faceta(C.Crema,Vector3.Lerp(m,r,.77f)+Vector3.forward*.006f,
                        Vector3.Lerp(m,q,.77f)+Vector3.forward*.006f,Vector3.Lerp(m,p,.77f)+Vector3.forward*.006f);
            }
        }

        void Bob()
        {
            Vector2[] contorno={new(-.38f,.86f),new(-.415f,1.04f),new(-.393f,1.16f),new(-.437f,1.32f),
                new(-.436f,1.56f),new(-.385f,1.735f),new(-.235f,1.755f),new(-.08f,1.72f),
                new(.08f,1.754f),new(.231f,1.739f),new(.36f,1.757f),new(.428f,1.65f),
                new(.418f,1.48f),new(.392f,1.337f),new(.412f,1.18f),new(.39f,1.026f),new(.336f,.86f)};
            Vector3 Esponja(Vector2 p,float z,float dentro)=>
                new Vector3(p.x*dentro,(p.y-1.295f)*dentro+1.295f,z);
            for(int i=0;i<contorno.Length;i++)
            {
                Vector2 a=contorno[i], b=contorno[(i+1)%contorno.Length];
                g.Superficie(C.Amarillo,Esponja(b,.229f,.94f),Esponja(a,.229f,.94f),Esponja(a,.177f,1),Esponja(b,.177f,1));
                g.Superficie(C.Amarillo,Esponja(b,-.175f,1),Esponja(a,-.175f,1),Esponja(a,-.219f,.94f),Esponja(b,-.219f,.94f));
                g.Superficie(C.Amarillo,Esponja(b,.177f,1),Esponja(a,.177f,1),Esponja(a,-.175f,1),Esponja(b,-.175f,1));
                g.Faceta(C.Amarillo,new Vector3(0,1.295f,.229f),Esponja(b,.229f,.94f),Esponja(a,.229f,.94f));
                g.Faceta(C.Amarillo,new Vector3(0,1.295f,-.219f),Esponja(a,-.219f,.94f),Esponja(b,-.219f,.94f));
            }
            g.Caja(C.Crema,0,.866f,0,.711f,.124f,.45f);
            g.Caja(C.Madera,0,.731f,-.014f,.70f,.177f,.459f);
            g.Caja(C.Carbon,0,.773f,.221f,.647f,.045f,.021f);
            g.Faceta(C.Rojo,new(-.049f,.889f,.244f),new(0,.912f,.247f),new(.049f,.889f,.244f));
            g.Caja(C.Rojo,0,.807f,.244f,.067f,.144f,.025f);
            g.Caja(C.Carbon,0,1.113f,.233f,.266f,.082f,.025f);
            Ovalo(C.Rojo,new(0,1.077f,.255f),new(.073f,.026f,.014f),10,5);
            Ovalo(C.Amarillo,new(0,1.339f,.292f),new(.050f,.050f,.092f),10,7);
            for(int lado=-1;lado<=1;lado+=2)
            {
                float x=lado*.106f;
                Ovalo(C.Crema,new(x,1.470f,.235f),new(.112f,.146f,.059f),14,9);
                Ovalo(C.CristalClaro,new(lado*.082f,1.460f,.289f),new(.061f,.073f,.027f),12,8);
                Ovalo(C.Carbon,new(lado*.076f,1.457f,.311f),new(.038f,.050f,.014f),10,8);
                Ovalo(C.Crema,new(lado*.066f,1.478f,.326f),new(.013f,.018f,.006f),8,5);
                for(int i=0;i<3;i++)
                    g.Barra(C.Carbon,new Vector3(x+(i-1)*.052f,1.580f,.250f),
                        new Vector3(x+(i-1)*.075f,1.646f,.247f),.015f,.015f);
                Ovalo(C.Oxido,new(lado*.202f,1.227f,.231f),new(.065f,.040f,.018f),9,7);
                g.Caja(C.Crema,lado*.043f,1.099f,.254f,.072f,.084f,.024f);
                g.Faceta(C.Crema,new(lado*.041f,.897f,.248f),new(lado*.155f,.908f,.249f),new(lado*.104f,.819f,.250f));
                g.Faceta(C.Crema,new(lado*.104f,.819f,.250f),new(lado*.155f,.908f,.249f),new(lado*.041f,.897f,.248f));
                g.Caja(C.Madera,lado*.172f,.650f,0,.244f,.13f,.423f);
                Huso(C.Amarillo,new(lado*.163f,.65f,.006f),new(lado*.174f,.36f,.023f),.052f,.055f,.044f,.055f);
                Huso(C.Crema,new(lado*.174f,.366f,.023f),new(lado*.182f,.16f,.031f),.052f,.061f,.055f,.063f);
                g.Prisma(C.Rojo,new(lado*.178f,.324f,.022f),.054f,.020f,12);
                g.Prisma(C.Azul,new(lado*.179f,.28f,.022f),.055f,.020f,12);
                Ovalo(C.Carbon,new(lado*.185f,.10f,.087f),new(.124f,.101f,.169f));
                Vector3 hombro=new(lado*.389f,1.282f,-.01f);
                Vector3 codo=new(lado*.482f,1.121f,.025f);
                Vector3 palma=new(lado*.537f,lado>0?1.382f:.970f,.163f);
                Huso(C.Crema,hombro,codo,.052f,.056f,.042f,.048f);
                Huso(C.Amarillo,codo,palma,.038f,.040f,.043f,.045f);
                Ovalo(C.Amarillo,palma,new(.055f,.075f,.038f));
                for(int i=0;i<3;i++)
                    Huso(C.Amarillo,palma+new Vector3((i-1)*.032f,0,0),
                        palma+new Vector3((i-1)*.044f,.083f,.019f),.014f,.015f,.011f,.013f);
            }
            for(int i=0;i<32;i++)
            {
                float x=Mathf.Sin(i*2.39f)*.346f,y=.95f+.75f*Mathf.Repeat(i*.618f,1);
                if(Mathf.Abs(x)<.245f && y>1.045f&&y<1.646f) continue;
                float radio=.014f+.024f*Mathf.Repeat(i*.373f,1);
                Ovalo(C.Hoja,new(x,y,.231f),new(radio,radio*.78f,.006f),8,5);
                Ovalo(C.Hoja,new(Mathf.Sign(x)*.408f,y,Mathf.Sin(i)*.149f),new(.006f,radio*.69f,radio),8,5);
            }
        }

        void Abejorro()
        {
            g.Caja(C.Carbon,0,.894f,0,.372f,.347f,.291f);
            g.Caja(C.AceroTren,0,1.168f,0,.411f,.342f,.285f);
            Huso(C.Carbon,new(0,1.105f,0),new(0,1.65f,0),.255f,.151f,.281f,.159f);
            Huso(C.Amarillo,new(0,1.665f,.017f),new(0,1.975f,.026f),.145f,.121f,.154f,.126f);
            g.Caja(C.AceroClaro,0,1.786f,.162f,.193f,.141f,.092f);
            g.Caja(C.Carbon,0,1.77f,.211f,.12f,.064f,.028f);
            g.Caja(C.Oxido,0,1.282f,.153f,.252f,.200f,.074f);
            for(int i=0;i<5;i++)
                g.Caja(C.AceroClaro,0,1.21f+i*.031f,.197f,.204f,.013f,.028f);
            for(int lado=-1;lado<=1;lado+=2)
            {
                Vector3 Rodilla=new(lado*.206f,.544f,.07f);
                Huso(C.AceroTren,new(lado*.117f,.912f,.012f),Rodilla,.094f,.109f,.106f,.10f);
                Huso(C.Amarillo,Rodilla,new(lado*.190f,.184f,.067f),.093f,.108f,.136f,.133f,.87f);
                g.Caja(C.Oxido,lado*.192f,.372f,.191f,.135f,.208f,.050f);
                g.Caja(C.AceroTren,lado*.203f,.108f,.078f,.277f,.189f,.379f);
                g.Caja(C.Amarillo,lado*.204f,.150f,.211f,.241f,.126f,.143f);
                Vector3 brazo=new(lado*.355f,1.412f,.04f),codo=new(lado*.449f,1.151f,.093f);
                Vector3 mano=new(lado*.467f,.966f,lado>0?.330f:.058f);
                Huso(C.AceroTren,brazo,codo,.124f,.106f,.079f,.085f);
                Huso(C.Amarillo,codo,mano,.101f,.094f,.077f,.085f);
                Ovalo(C.AceroTren,mano,new(.076f,.096f,.074f));
                g.Caja(C.Amarillo,lado*.332f,1.558f,.025f,.252f,.258f,.298f);
                g.Caja(C.Oxido,lado*.332f,1.679f,-.003f,.242f,.066f,.287f);
                g.Caja(C.Amarillo,lado*.16f,1.49f,.193f,.272f,.227f,.136f);
                g.Caja(C.CristalClaro,lado*.171f,1.524f,.27f,.178f,.080f,.033f);
                g.Caja(C.AceroTren,lado*.243f,1.459f,.273f,.086f,.042f,.032f);
                g.Prisma(C.Carbon,new Vector3(lado*.355f,1.568f,-.120f),.136f,.116f,12,-1,Quaternion.Euler(0,0,90));
                g.Prisma(C.AceroClaro,new Vector3(lado*.420f,1.568f,-.120f),.075f,.033f,12,-1,Quaternion.Euler(0,0,90));
                g.Barra(C.Amarillo,new Vector3(lado*.172f,1.841f,-.049f),new Vector3(lado*.149f,2.035f,-.08f),.046f,.041f);
                g.Caja(C.CristalClaro,lado*.065f,1.872f,.159f,.071f,.046f,.047f);
                g.Caja(C.Carbon,lado*.119f,1.760f,.125f,.062f,.161f,.073f);
                g.Barra(C.Amarillo,new Vector3(lado*.305f,1.323f,-.171f),new Vector3(lado*.371f,1.664f,-.229f),.151f,.068f);
            }
        }

        void Ovalo(C color,Vector3 centro,Vector3 escala,int lados=12,int filas=7)
        {
            Vector3 P(int l,int f)
            {
                float a=l*Mathf.PI*2/lados,b=(f/(float)filas-.5f)*Mathf.PI;
                return centro+Vector3.Scale(escala,new Vector3(Mathf.Cos(a)*Mathf.Cos(b),Mathf.Sin(b),Mathf.Sin(a)*Mathf.Cos(b)));
            }
            for(int f=0;f<filas;f++)
            for(int l=0;l<lados;l++)
            {
                if(f==0) g.Faceta(color,P(l,f),P(l,f+1),P(l+1,f+1));
                else if(f==filas-1) g.Faceta(color,P(l,f),P(l,f+1),P(l+1,f));
                else g.Superficie(color,P(l,f),P(l,f+1),P(l+1,f+1),P(l+1,f));
            }
        }

        void Huso(C color,Vector3 a,Vector3 b,float w,float d,float wFinal,float dFinal,float centro=1.1f)
        {
            Vector3 direccion=(b-a).normalized;
            Vector3 eje=Vector3.Cross(direccion,Vector3.forward).normalized, otro=Vector3.Cross(eje,direccion);
            if(eje.sqrMagnitude<.02f) {eje=Vector3.right; otro=Vector3.up;}
            Vector3 Anillo(int tramo,int lado)
            {
                float fase=lado*Mathf.PI/5f;
                float u=tramo==0?0:tramo==1?.44f:1;
                float volumen=tramo==1?centro:1;
                return Vector3.Lerp(a,b,u)+volumen*(eje*Mathf.Cos(fase)*Mathf.Lerp(w,wFinal,u)+
                    otro*Mathf.Sin(fase)*Mathf.Lerp(d,dFinal,u));
            }
            for(int i=0;i<10;i++)
            {
                g.Superficie(color,Anillo(0,i),Anillo(0,i+1),Anillo(1,i+1),Anillo(1,i));
                g.Superficie(color,Anillo(1,i),Anillo(1,i+1),Anillo(2,i+1),Anillo(2,i));
                g.Faceta(color,a,Anillo(0,i+1),Anillo(0,i));
                g.Faceta(color,b,Anillo(2,i),Anillo(2,i+1));
            }
        }
    }
}
