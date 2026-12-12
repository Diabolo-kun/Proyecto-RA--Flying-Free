using System;
using UnityEngine;
using C=AcabadoCalle;

internal sealed partial class ExpansionNY
{
    void EscaparatesBroadway(GeometriaCalle g,Vector3 p,Quaternion giro,float w,int tipo)
    {
        string[] locales={"EMPIRE THEATRE","LATE EDITION","NIGHT OWL RECORDS","BROADWAY SOUVENIRS",
            "ASTOR COFFEE","THE MARQUEE","WEST 46 DELI","CITY CAMERA"};
        C[] toldos={C.Rojo,C.ToldoAzul,C.Oxido,C.ToldoVerde,C.Terracota,C.Rojo,C.ToldoVerde,C.Vidrio};
        int negocio=(Mathf.RoundToInt(p.z*.27f)+tipo)%locales.Length;
        bool teatro=negocio==0||negocio==5;
        C fachada=teatro?C.Carbon:C.AceroTren;
        Vector3 Pos(float x,float y,float z)=>p+giro*new Vector3(x,y,z);

        Caja(C.Carbon,0,1.82f,.077f,w-.19f,3.54f,.30f);
        Caja(C.Piedra,0,.26f,-.205f,w-.22f,.26f,.34f);
        float modulo=w/6.25f;
        for(int i=0;i<6;i++)
        {
            float x=(i-2.5f)*modulo;
            bool puerta=i==2||teatro&&i==3;
            Caja(C.AceroVerde,x,1.66f,-.156f,modulo*.90f,2.77f,.168f);
            Caja(i%2==0?C.Vidrio:C.CristalClaro,x,1.68f,-.254f,modulo*.79f,2.46f,.047f);
            Caja(C.Carbon,x,2.05f,-.279f,modulo*.83f,.059f,.061f);
            Caja(C.Carbon,x+modulo*.39f,1.57f,-.292f,.062f,2.36f,.060f);
            Caja(C.Luz,x,2.72f,-.293f,modulo*.70f,.103f,.068f);
            if(puerta)
            {
                Caja(C.AceroTren,x,.24f,-.286f,modulo*.72f,.24f,.069f);
                Caja(C.AceroClaro,x+.24f,1.18f,-.337f,.135f,.055f,.056f);
                Caja(C.AceroClaro,x-.20f,1.18f,-.337f,.135f,.055f,.056f);
            }
            else
            {
                Caja(C.AceroTren,x,.47f,-.295f,modulo*.77f,.30f,.075f);
                Caja(toldos[negocio],x,1.34f,-.301f,modulo*.68f,.40f,.047f);
                Caja(C.Luz,x,1.43f,-.326f,modulo*.57f,.039f,.034f);
                for(int repisa=0;repisa<2;repisa++)
                {
                    float y=.80f+repisa*.21f;
                    Caja(C.Piedra,x,y,-.322f,modulo*.66f,.029f,.049f);
                    for(int obj=0;obj<4;obj++)
                    {
                        float prenda=x+(obj-1.5f)*modulo*.12f;
                        C cartel=(obj+repisa+negocio)%3==0?C.Crema:obj%2==0?C.Terracota:C.ToldoAzul;
                        Caja(cartel,prenda,y+.063f,-.339f,modulo*.080f,.102f,.033f);
                    }
                }
            }
        }

        Caja(fachada,0,3.18f,-.217f,w-.27f,.53f,.52f);
        Caja(C.AceroClaro,0,3.49f,-.347f,w-.20f,.062f,.46f);
        Caja(C.Carbon,0,3.14f,-.487f,w*.72f,.39f,.033f);
        rotulo(locales[negocio],Pos(0,3.14f,-.512f),giro.eulerAngles.y,teatro?.30f:.205f);

        if(teatro)
        {
            // La marquesina baja cuelga de ménsulas de la fachada y deja el paso libre.
            Caja(C.Carbon,0,2.82f,-.91f,w*.65f,.14f,1.54f);
            Caja(C.Rojo,0,2.90f,-1.69f,w*.65f,.23f,.16f);
            Caja(C.AceroClaro,0,3.055f,-1.68f,w*.655f,.047f,.155f);
            Caja(C.Amarillo,0,2.735f,-1.65f,w*.638f,.060f,.12f);
            for(int i=0;i<18;i++)
                Caja(C.Luz,(i-8.5f)*(w*.035f),2.79f,-1.718f,.074f,.071f,.058f);
            foreach(float lado in new[] {-1f,1f})
            {
                g.Barra(C.AceroClaro,Pos(lado*w*.275f,3.42f,-.12f),Pos(lado*w*.275f,2.91f,-1.52f),.083f,.093f);
                Caja(C.AceroTren,lado*w*.437f,1.47f,-.37f,.55f,1.26f,.131f);
                Caja(C.Oxido,lado*w*.437f,1.47f,-.442f,.45f,1.13f,.051f);
                Caja(C.Amarillo,lado*w*.437f,1.54f,-.470f,.315f,.049f,.033f);
            }
        }
        else
        {
            for(int i=0;i<6;i++)
            {
                float x=(i-2.5f)*modulo;
                if(i==2 || i==5) continue;
                g.Barra(i%2==0?toldos[negocio]:C.Piedra,Pos(x,2.93f,-.24f),Pos(x,2.70f,-.86f),
                    modulo*.91f,.087f);
                Caja(toldos[negocio],x,2.64f,-.856f,modulo*.91f,.118f,.084f);
            }
        }

        void Caja(C color,float x,float y,float z,float ancho,float alto,float fondo) =>
            g.Barra(color,Pos(x,y,z-fondo*.5f),Pos(x,y,z+fondo*.5f),ancho,alto);
    }

    void DecorarPlazasBroadway(GeometriaCalle g,Action<float,float,float,float> reservar)
    {
        foreach(var (x,z) in new[] {(-11.98f,122.4f),(-23.9f,123.51f),(14.55f,29.52f),(16.78f,43.68f),(-12.15f,106.10f)})
        {
            bool plaza=Mathf.Abs(x)>8.86f;
            float suelo=plaza?.085f:.098f;
            if(OcupadoPorFachada(new Vector2(x,z))) continue;
            g.Prisma(C.Piedra,new Vector3(x,suelo+.221f,z),.43f,.44f,10,.56f);
            g.Prisma(C.AceroClaro,new Vector3(x,suelo+.443f,z),.566f,.058f,10,.569f);
            g.Prisma(C.Tierra,new Vector3(x,suelo+.478f,z),.489f,.027f,10);
            for(int i=0;i<9;i++)
            {
                float angulo=i*2.39f, radio=.12f+.10f*(i%4);
                Vector3 p=new(x+Mathf.Sin(angulo)*radio,suelo+.49f,z+Mathf.Cos(angulo)*radio);
                Vector3 punta=p+new Vector3(Mathf.Sin(angulo)*.12f,.18f+(i%3)*.10f,Mathf.Cos(angulo)*.12f);
                g.Barra(C.Hoja,p,punta,.031f,.033f);
                g.Prisma(i%3==0?C.FlorMalva:i%3==1?C.Amarillo:C.HojaClara,punta,.069f,.043f,7,.060f);
            }
            reservar(x,z,1.34f,1.34f);
        }

        foreach(var (x,z) in new[] {(-22.15f,120.30f),(-20.67f,121.12f),(21.54f,35.65f),(-17.23f,104.66f)})
        {
            if(OcupadoPorFachada(new Vector2(x,z))) continue;
            const float suelo=.086f;
            g.Prisma(C.Carbon,new Vector3(x,suelo+.38f,z),.042f,.73f,8);
            g.Prisma(C.Rojo,new Vector3(x,suelo+.758f,z),.42f,.056f,12);
            g.Prisma(C.AceroVerde,new Vector3(x,suelo+.04f,z),.21f,.057f,8);
            for(int i=0;i<3;i++)
            {
                float rad=i*(Mathf.PI*2/3);
                var giro=Quaternion.Euler(0,rad*Mathf.Rad2Deg,0);
                Vector3 p=new Vector3(x,suelo,z)+giro*new Vector3(0,0,.58f);
                g.Barra(C.Rojo,p+giro*new Vector3(-.171f,.445f,0),
                    p+giro*new Vector3(.171f,.445f,0),.32f,.048f);
                g.Barra(C.Rojo,p+giro*new Vector3(-.173f,.69f,.167f),
                    p+giro*new Vector3(.173f,.69f,.167f),.051f,.24f);
                foreach(float lado in new[] {-1f,1f})
                {
                    g.Barra(C.Carbon,p+giro*new Vector3(lado*.153f,0,.117f),
                        p+giro*new Vector3(lado*.153f,.80f,.17f),.029f,.027f);
                    g.Barra(C.Carbon,p+giro*new Vector3(lado*.153f,0,-.116f),
                        p+giro*new Vector3(lado*.153f,.444f,-.096f),.029f,.027f);
                }
            }
            reservar(x,z,2.08f,2.08f);
        }

        foreach(var (lado,z) in new[] {(-1,27.28f),(1,60.9f),(-1,105.5f),(1,121.6f)})
        {
            float x=lado*6.79f;
            for(int i=0;i<3;i++)
            {
                float p=z+i*.73f;
                g.Prisma(C.AceroClaro,new Vector3(x,.429f,p),.072f,.66f,8);
                g.Prisma(C.Carbon,new Vector3(x,.14f,p),.125f,.088f,8);
                g.Prisma(C.Amarillo,new Vector3(x,.744f,p),.073f,.067f,8,.048f);
                reservar(x,p,.34f,.36f);
            }
        }

        // Dos mástiles con banners de distrito en el paseo peatonal.
        foreach(var (x,z) in new[] {(-8.76f,119.85f),(8.64f,31.72f)})
        {
            float piso=.096f;
            g.Prisma(C.Carbon,new Vector3(x,piso+.095f,z),.136f,.19f,8);
            g.Prisma(C.AceroTren,new Vector3(x,piso+2.14f,z),.054f,4.27f,10);
            foreach(float y in new[] {3.99f,2.68f})
                g.Barra(C.AceroTren,new Vector3(x,y,z),new Vector3(x+Mathf.Sign(x)*.69f,y,z),.048f,.047f);
            float centro=x+Mathf.Sign(x)*.363f;
            g.Caja(C.Oxido,centro,3.34f,z,.551f,1.31f,.054f);
            g.Caja(C.Amarillo,centro,3.67f,z-.035f,.43f,.125f,.024f);
            g.Caja(C.Crema,centro,3.012f,z-.036f,.34f,.066f,.024f);
            rotulo("NYC",new Vector3(centro,3.40f,z-.045f),0,.136f);
            reservar(x,z,.38f,.46f);
        }
    }
}
