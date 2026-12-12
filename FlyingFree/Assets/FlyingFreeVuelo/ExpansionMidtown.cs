using System;
using UnityEngine;
using C=AcabadoCalle;

internal sealed partial class ExpansionNY
{
    void Museo(GeometriaCalle g)
    {
        const float entrada=20.25f, garden=100.5f, salida=137.4f;
        Entrada(g,0,entrada);
        Entrada(g,salida,LargoMuseo);
        AvenidaTransversal(g,7.7f,12.2f);
        AvenidaTransversal(g,LargoMuseo-8.6f,12.7f);
        Cebra(g,13.85f);
        Cebra(g,LargoMuseo-3.1f);
        foreach(float lado in new[] {-1f,1f})
        {
            Sandstone(g,lado*7.58f,.778f,2.54f,1.556f,.096f);
            Sandstone(g,lado*13.4f,17.4f,14.15f,6.34f,.14f);
            Sandstone(g,lado*13.4f,142.02f,14.15f,8.6f,.14f);
            g.Caja(C.Asfalto,lado*18.23f,-.043f,77.32f,7.60f,.150f,117.32f);
            Sandstone(g,lado*12.98f,77.32f,2.62f,117.32f,.119f);
            Sandstone(g,lado*23.02f,77.32f,1.96f,117.32f,.119f);
            for(int i=0;i<5;i++)
            {
                float z=33.75f+i*20.8f;
                ArquitecturaNY.Farola(g,lado*23.14f,z,(int)lado,luces);
                g.Caja(C.Bordillo,lado*21.99f,.089f,z,.233f,.149f,17.4f);
                g.Caja(C.Blanca,lado*18.18f,.040f,z,.074f,.013f,3.87f);
            }
            ArquitecturaNY.Farola(g,lado*7.21f,14.9f,(int)lado,luces);
            ArquitecturaNY.Farola(g,lado*7.19f,141.9f,(int)lado,luces);
            for(int i=0;i<7;i++)
                ArquitecturaNY.Fachada(g,(int)lado,10.3f+i*20.8f,15.45f,18.3f+i%3*5.4f,
                    i%2==0?C.Piedra:C.Carbon,C.ToldoAzul,i%2==1,true,false,false,24.4f);
        }

        // La marquesina fina y el vidrio exponen la escalera negra desde W 53 St.
        Sandstone(g,0,17.4f,15.44f,6.0f,.115f);
        Sandstone(g,0,60.2f,22.2f,79.8f,.14f);
        g.Caja(C.Carbon,0,5.30f,19.28f,16.3f,.23f,4.56f,true);
        g.Caja(C.AceroClaro,0,5.171f,19.38f,16.34f,.035f,4.74f);
        for(int i=-4;i<=4;i++) g.Caja(C.Luz,i*1.51f,5.133f,17.94f,.88f,.022f,.088f);

        for(int lado=-1;lado<=1;lado+=2)
        {
            float x=lado*7.51f;
            g.Caja(C.AceroClaro,x,5.57f,21.32f,1.04f,11.01f,.60f,true);
            for(int i=0;i<4;i++)
            {
                float a=lado*(3.52f+i*1.02f);
                g.Caja(C.VidrioJardin,a,2.59f,21.38f,1.02f,4.91f,.060f,true);
                g.Caja(C.Carbon,a-.514f,2.58f,21.32f,.065f,5.07f,.117f);
            }
            g.Caja(C.VidrioJardin,lado*6.27f,7.98f,21.36f,3.55f,4.45f,.084f);
            g.Caja(C.Piedra,lado*10.15f,9.63f,25.9f,4.90f,19.40f,10.09f,true);
        }
        g.Caja(C.VidrioJardin,0,8.17f,21.20f,13.85f,4.10f,.074f);
        for(int i=-5;i<=5;i++)
            g.Caja(C.Carbon,i*1.23f,8.26f,21.16f,.054f,6.16f,.106f);
        g.Caja(C.AceroClaro,0,11.17f,20.72f,17.0f,.157f,1.29f);
        Placa(g,"MoMA",-6.46f,3.78f,21.29f,2.50f,.91f);
        g.Caja(C.Carbon,0,4.51f,21.31f,8.52f,.39f,.245f);
        rotulo("THE MUSEUM OF MODERN ART",new Vector3(0,4.51f,21.173f),0,.211f);

        // Atrio de doble altura, escalera a la izquierda y sala expositiva al fondo.
        g.Caja(C.AceroClaro,0,10.63f,34.3f,21.88f,.185f,26.35f);
        g.Caja(C.Piedra,0,6.12f,74.62f,21.83f,.20f,53.45f,true);
        g.Caja(C.AceroClaro,0,8.35f,47.41f,21.91f,4.35f,.260f);
        g.Caja(C.Carbon,0,10.76f,47.46f,22.03f,.12f,.29f);
        foreach(float lado in new[] {-1f,1f})
        {
            g.Caja(C.Piedra,lado*10.73f,6.39f,74.67f,.42f,.37f,53.2f);
            g.Caja(C.AceroClaro,lado*10.71f,6.62f,74.67f,.48f,.13f,53.2f);
            for(int i=0;i<3;i++)
            {
                float z=56.45f+i*16.31f, x=lado*(6.85f+i%2*.26f);
                g.Caja(C.Carbon,x,6.294f,z,3.10f,.142f,2.41f);
                g.Caja(C.AceroClaro,x,6.58f,z,2.89f,.45f,2.14f);
                g.Caja(C.Junta,x,6.813f,z,2.56f,.051f,1.81f);
                for(int lama=0;lama<6;lama++)
                    g.Caja(C.Carbon,x,6.842f,z+(lama-2.5f)*.259f,2.28f,.020f,.079f);
            }
        }
        foreach(float lado in new[] {-1f,1f})
        {
            g.Caja(C.Crema,lado*10.7f,3.32f,62.25f,.31f,6.6f,80.8f,true);
            g.Caja(C.Crema,lado*10.7f,8.34f,35.65f,.31f,3.43f,27.77f);
            g.Caja(C.Crema,lado*10.52f,2.50f,46.6f,.14f,3.98f,8.75f);
            for(int panel=0;panel<5;panel++)
            {
                float zz=54.61f+panel*8.92f, xx=lado*10.48f;
                g.Caja(C.Carbon,xx,2.68f,zz,.143f,2.30f,3.48f);
                g.Caja(panel%2==0?C.Crema:C.AceroClaro,xx-lado*.079f,2.68f,zz,.035f,2.12f,3.30f);
                for(int n=0;n<9;n++)
                {
                    float desplazamiento=(n-4)*.303f;
                    float y=2.69f+.30f*Mathf.Sin(n*.95f+panel);
                    C color=(panel+n)%3==0?C.Oxido:(panel+n)%3==1?C.Azul:C.AceroVerde;
                    g.Caja(color,xx-lado*.103f,y,zz+desplazamiento,.014f,.41f+n%3*.29f,.283f);
                }
                g.Caja(C.Crema,xx-lado*.095f,1.75f,zz+2.21f,.043f,.204f,.33f);
                g.Caja(C.Carbon,xx-lado*.18f,4.59f,zz,.31f,.098f,1.13f);
                g.Caja(C.Luz,xx-lado*.254f,4.527f,zz,.11f,.039f,1.05f);
            }
            for(int i=0;i<10;i++)
            {
                float z=25.60f+i*7.7f;
                g.Caja(C.Carbon,lado*7.90f,4.15f,z,.191f,8.02f,.22f);
                g.Caja(C.Crema,lado*6.94f,5.66f,z,2.69f,.12f,1.02f);
                g.Caja(C.Luz,lado*6.94f,5.58f,z,2.62f,.022f,.28f);
                if(i%2==1)
                {
                    g.Caja(C.Madera,lado*6.24f,.54f,z,1.04f,.107f,2.14f);
                    for(int n=-1;n<=1;n+=2) g.Caja(C.Carbon,lado*6.24f,.291f,z+n*.77f,.66f,.44f,.087f);
                }
            }
        }
        g.Caja(C.Carbon,-7.12f,5.94f,39.58f,2.7f,.26f,12.07f);
        g.Caja(C.VidrioJardin,-5.75f,6.54f,39.58f,.068f,1.04f,11.9f);
        for(int i=0;i<25;i++)
        {
            float z=26.6f+i*.291f, y=.238f+i*.225f;
            g.Caja(C.Carbon,-6.59f,y-.055f,z,2.30f,.24f,.315f);
            if(i%3==0) g.Caja(C.AceroClaro,-5.53f,y+.431f,z,.056f,1.02f,.067f);
        }
        g.Barra(C.Carbon,new Vector3(-5.53f,1.23f,26.54f),new Vector3(-5.53f,6.761f,33.84f),.081f,.082f);
        g.Caja(C.Crema,6.05f,.75f,28.5f,3.76f,1.31f,1.04f,true);
        g.Caja(C.Carbon,6.05f,1.416f,28.49f,3.89f,.083f,1.17f);
        Placa(g,"TICKETS",6.02f,1.158f,27.99f,1.28f,.42f);
        modelos.Persona(raiz,new Vector3(6.32f,.143f,29.48f),170f,4,"Recepción del museo",ModelosDeLaCiudad.Gesto.Cobrar);

        Placa(g,"1   THE ATRIUM",-6.39f,4.28f,25.56f,2.62f,.48f);
        g.Barra(C.AceroClaro,new Vector3(-7.90f,4.34f,25.60f),
            new Vector3(-6.57f,4.34f,25.60f),.088f,.10f);
        Placa(g,"2   COLLECTION GALLERIES",0,4.42f,50.13f,4.28f,.41f);
        Placa(g,"3   SCULPTURE GARDEN",0,4.50f,99.2f,3.88f,.47f);
        foreach(float x in new[] {-1.58f,1.58f})
            g.Barra(C.AceroClaro,new Vector3(x,4.67f,99.2f),new Vector3(x,6.03f,99.2f),.047f,.052f);

        // Instalación original suspendida con cables visibles.
        for(int i=0;i<12;i++)
        {
            float z=32.0f+i*.95f, x=2.92f*Mathf.Sin(i*.73f);
            float y=5.28f+1.70f*Mathf.Sin(i*.41f);
            g.Barra(C.AceroClaro,new Vector3(x,10.50f,z),new Vector3(x,y+.55f,z),.024f,.025f);
            g.Prisma(i%2==0?C.Oxido:C.Azul,new Vector3(x,y,z),.53f,.978f,6,.22f,Quaternion.Euler(16*i,22*i,-12*i));
        }
        g.Caja(C.Crema,0,4.72f,50.31f,21.26f,2.62f,.31f,true);
        Galeria(55.1f,1.95f,0);
        Galeria(67.8f,-2.14f,1);
        Galeria(81.0f,2.05f,2);
        Galeria(94.2f,-1.85f,0);
        foreach(float z in new[] {54.85f,65.12f,77.04f,89.35f,96.3f})
        {
            g.Barra(C.Carbon,new Vector3(-7f,5.85f,z),new Vector3(7f,5.85f,z),.071f,.070f);
            foreach(float x in new[] {-5.6f,-2.8f,0f,2.8f,5.6f})
                g.Caja(C.Luz,x,5.68f,z,.13f,.24f,.148f);
        }
        for(int i=0;i<8;i++)
        {
            float z=51.5f+i*5.67f;
            float x=i%2==0?-7.16f:7.11f;
            modelos.Persona(raiz,new Vector3(x,.142f,z),i%2==0?-60f:70f,i%5,
                "Visitante del museo",i%3==0?ModelosDeLaCiudad.Gesto.ConsultarHora:ModelosDeLaCiudad.Gesto.MirarVias);
        }

        Sandstone(g,0,118.84f,22.3f,37.13f,.125f);
        foreach(float lado in new[] {-1f,1f})
        {
            g.Caja(C.Piedra,lado*10.25f,2.33f,119.7f,.53f,4.64f,36.3f);
            g.Caja(C.AceroClaro,lado*10.25f,4.62f,119.7f,.75f,.146f,36.3f);
            float x=lado*6.00f;
            g.Caja(C.Piedra,x,.324f,117.1f,4.85f,.51f,14.6f);
            g.Caja(C.Agua,x,.577f,117.1f,4.60f,.032f,14.35f);
            g.Caja(C.Piedra,x,.634f,117.1f,1.36f,.118f,1.28f);
            for(int i=0;i<4;i++)
            {
                float zz=103.65f+i*7.6f;
                g.Prisma(C.Piedra,new Vector3(lado*9.19f,.258f,zz),.77f,.245f,8);
                Abedul(lado*9.19f,zz,i%3);
                float jardinera=lado*7.53f;
                g.Caja(C.Piedra,jardinera,.296f,zz-1.10f,1.30f,.35f,1.32f);
                g.Caja(C.Madera,jardinera,.485f,zz-1.10f,1.34f,.063f,1.38f);
                for(int n=0;n<4;n++)
                    g.Prisma(n%2==0?C.Hoja:C.HojaClara,
                        new Vector3(jardinera+(n-1.5f)*.25f,.54f+n%2*.08f,zz-1.1f),.28f,.42f,6,.22f);
                if(i%2==1)
                {
                    g.Caja(C.Madera,lado*8f,.575f,zz+.62f,.52f,.125f,1.42f);
                    for(int pie=-1;pie<=1;pie+=2)
                        g.Caja(C.Carbon,lado*8f,.32f,zz+.62f+pie*.54f,.34f,.39f,.08f);
                }
            }
        }
        for(int i=0;i<6;i++)
        {
            float a=i*Mathf.PI/3f;
            Vector3 p=new(.54f+Mathf.Cos(a)*1.08f,2.58f+Mathf.Sin(a)*1.08f,119.3f);
            Vector3 q=new(.54f+Mathf.Cos(a+.94f)*1.08f,2.58f+Mathf.Sin(a+.94f)*1.08f,119.3f);
            // Desplazada hacia un lado para dejar una línea clara hacia la puerta de 54 St.
            p.x+=2.6f; q.x+=2.6f;
            g.Barra(C.Oxido,p,q,.198f,.217f);
        }
        g.Caja(C.Piedra,3.14f,.55f,119.31f,1.74f,.86f,1.81f,true);
        g.Barra(C.Oxido,new Vector3(3.14f,.97f,119.31f),new Vector3(3.14f,1.78f,119.31f),.26f,.28f,true);
        g.Caja(C.Piedra,-3.92f,.61f,129.27f,1.76f,1.0f,1.94f,true);
        g.Prisma(C.AceroVerde,new Vector3(-3.92f,1.74f,129.27f),.74f,1.36f,6,.33f,Quaternion.Euler(16f,0f,22f));
        g.Caja(C.Carbon,0,4.65f,136.75f,21.17f,.25f,2.62f,true);
        Placa(g,"W 54 ST",0,4.32f,135.48f,1.83f,.49f);

        void Galeria(float z,float x,int estilo)
        {
            float exterior=x>0?1f:-1f;
            float ancho=3.63f;
            g.Caja(C.AceroClaro,x,1.66f,z,ancho,3.05f,.22f,true);
            g.Caja(C.Carbon,x,1.92f,z-.125f,2.68f,1.87f,.091f);
            g.Caja(C.Crema,x,1.92f,z-.182f,2.52f,1.71f,.049f);
            for(int i=0;i<5;i++)
            {
                float a=x+(i-2)*.438f, y=1.96f+.38f*Mathf.Sin(i+estilo);
                C pigmento=(i+estilo)%3==0?C.Oxido:(i+estilo)%3==1?C.Azul:C.Rojo;
                g.Caja(pigmento,a,y,z-.212f,.39f,.73f+(i%3)*.12f,.011f);
                g.Caja(C.Carbon,a+.13f,y-.1f,z-.22f,.091f,.57f,.010f);
            }
            g.Caja(C.Crema,x+exterior*1.58f,1.23f,z-.141f,.289f,.195f,.052f);
            g.Caja(C.Piedra,x-exterior*.15f,.44f,z+1.66f,1.15f,.61f,1.21f,true);
            g.Prisma(estilo==1?C.LadrilloMuelle:C.AceroVerde,new Vector3(x,.996f,z+1.65f),
                .39f,.647f,7,.16f,Quaternion.Euler(estilo*18f,0,estilo*11f));
        }

        void Abedul(float x,float z,int variante)
        {
            g.Barra(C.Crema,new Vector3(x,.28f,z),new Vector3(x+.14f,3.14f,z-.08f),.135f,.14f);
            for(int i=0;i<6;i++)
            {
                float y=.62f+i*.36f;
                g.Caja(C.Carbon,x+.017f+i*.017f,y,z-.078f,.105f,.032f,.034f);
            }
            g.Barra(C.Crema,new Vector3(x,1.91f,z),new Vector3(x-.44f,3.58f,z+.14f),.075f,.077f);
            for(int i=0;i<4;i++)
                g.Prisma((i+variante)%2==0?C.Hoja:C.HojaClara,
                    new Vector3(x+(i-1.5f)*.41f,3.08f+i%2*.51f,z+(i%3-1)*.43f),.785f,.874f,7,.36f);
        }
    }

    static void AvenidaTransversal(GeometriaCalle g,float z,float ancho)
    {
        for(int lado=-1;lado<=1;lado+=2)
            g.Caja(C.Asfalto,lado*43.65f,-.046f,z,74.7f,.148f,ancho);
        foreach(float lado in new[] {-1f,1f})
            for(int i=0;i<12;i++)
                g.Caja(C.Freno,lado*(8f+i*5.94f),.031f,z,.052f+2.35f,.011f,.069f);
    }

    static void Cebra(GeometriaCalle g,float z)
    {
        for(int i=-8;i<=8;i++)
            g.Caja(C.Blanca,i*.74f,.044f,z,.49f,.012f,2.62f);
    }

}
