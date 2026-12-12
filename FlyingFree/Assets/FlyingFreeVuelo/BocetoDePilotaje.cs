using UnityEngine;

internal sealed class BocetoDePilotaje
{
    readonly Transform izquierda,derecha;
    readonly LineRenderer[] avion=new LineRenderer[4];
    readonly LineRenderer[] flechas=new LineRenderer[3];
    readonly Vector3[][] puntos=new Vector3[4][];
    readonly Vector3[][] papel=
    {
        new[] {new Vector3(0,.01f,.36f),new(-.38f,0,-.21f),new(-.057f,-.044f,-.13f),
            new(0,-.067f,-.28f),new(.057f,-.044f,-.13f),new(.38f,0,-.21f),new(0,.01f,.36f)},
        new[] {new Vector3(0,.01f,.36f),new(0,-.067f,-.28f)},
        new[] {new Vector3(-.057f,-.044f,-.13f),new(0,.01f,.36f),new(.057f,-.044f,-.13f)},
        new[] {new Vector3(-.27f,0,-.14f),new(-.145f,-.018f,-.11f),new(-.31f,0,-.18f)}
    };
    readonly int gesto;
    readonly Vector3[] trazo=new Vector3[5];

    internal BocetoDePilotaje(Transform tarjeta,ArteDelVuelo arte,Material tinta,Material lapiz,Material acento,int gesto)
    {
        this.gesto=gesto;
        for(int i=0;i<avion.Length;i++)
        {
            avion[i]=Linea(tarjeta,"Avión dibujado",i==3?lapiz:tinta,i==0?.0077f:.0046f);
            puntos[i]=new Vector3[papel[i].Length];
            avion[i].positionCount=puntos[i].Length;
        }
        izquierda=Mando(-1);
        derecha=Mando(1);
        for(int i=0;i<flechas.Length;i++)
            flechas[i]=Linea(tarjeta,"Trazo de movimiento",acento,.0076f);

        Transform Mando(float lado)
        {
            var n=ArteDelVuelo.Nodo(tarjeta,lado<0?"Mando izquierdo":"Mando derecho",Vector3.zero);
            Dibujo(n,tinta,.0069f,new(-.043f,-.060f),new(-.049f,.041f),new(-.037f,.071f),
                new(-.012f,.080f),new(.030f,.063f),new(.047f,.039f),
                new(.034f,.003f),new(.025f,-.052f),new(.013f,-.073f),new(-.027f,-.075f),new(-.043f,-.060f));
            Dibujo(n,lapiz,.0047f,new(-.036f,.039f),new(-.062f,.077f),new(-.057f,.105f),
                new(-.023f,.126f),new(.023f,.118f),new(.062f,.087f),new(.056f,.062f),new(.044f,.054f));
            Dibujo(n,acento,.0072f,new(.035f,.023f),new(.027f,.002f));
            Dibujo(n,tinta,.0046f,new(-.013f,.058f),new(.008f,.060f),new(.018f,.043f),
                new(.004f,.035f),new(-.013f,.042f),new(-.013f,.058f));
            // Contorno de la mano y tres líneas de los dedos alrededor del mango.
            Dibujo(n,tinta,.0061f,new(.078f,-.112f),new(.063f,-.064f),new(.061f,-.030f),
                new(.040f,-.008f),new(.009f,-.005f),new(.003f,-.020f),
                new(.031f,-.031f),new(.033f,-.052f),new(.010f,-.067f),
                new(-.026f,-.068f),new(-.038f,-.085f),new(-.035f,-.106f));
            for(int i=0;i<3;i++)
                Dibujo(n,lapiz,.0036f,new(.058f,-.036f-i*.013f),new(.038f,-.041f-i*.013f));
            n.localScale=new Vector3(-lado,1,1);
            return n;
        }

        LineRenderer Linea(Transform nodo,string nombre,Material material,float ancho)
        {
            var linea=arte.Linea(nodo,nombre,material,ancho,false);
            linea.numCapVertices=2;
            return linea;
        }

        void Dibujo(Transform nodo,Material material,float ancho,params Vector2[] p)
        {
            LineRenderer linea=Linea(nodo,"Línea de lápiz",material,ancho);
            linea.positionCount=p.Length;
            for(int i=0;i<p.Length;i++) linea.SetPosition(i,new Vector3(p[i].x,p[i].y,-.018f));
        }

        Animar(0);
    }

    internal void Animar(float tiempo)
    {
        float fase=Mathf.Repeat(tiempo,3.8f);
        float esfuerzo=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.36f,1.30f,fase))*
            (1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(2.58f,3.42f,fase)));
        int direccion=gesto==0?(Mathf.FloorToInt(tiempo/3.8f)%2==0?1:-1):gesto==1?1:-1;
        float giro=gesto==0?esfuerzo*direccion:0;
        float cabeceo=gesto==0?0:esfuerzo*direccion;
        Quaternion pose=Quaternion.Euler(-cabeceo*29,12+giro*25,-giro*32);
        for(int trazo=0;trazo<avion.Length;trazo++)
        {
            for(int i=0;i<puntos[trazo].Length;i++)
            {
                Vector3 p=pose*papel[trazo][i];
                puntos[trazo][i]=new Vector3(p.x*.80f+giro*.055f,p.y*.56f+p.z*.30f+.034f+cabeceo*.016f,-.030f);
            }
            avion[trazo].SetPositions(puntos[trazo]);
        }

        float alturaMandos=-.073f+cabeceo*.051f;
        float inclinacionMandos=-cabeceo*25f;
        izquierda.SetLocalPositionAndRotation(new Vector3(-.34f,alturaMandos+giro*.068f,0),
            Quaternion.Euler(inclinacionMandos,0,-12-giro*13));
        derecha.SetLocalPositionAndRotation(new Vector3(.34f,alturaMandos-giro*.068f,0),
            Quaternion.Euler(inclinacionMandos,0,12-giro*13));

        if(gesto==0)
        {
            Flecha(flechas[0],new(-.48f,-.125f),new(-.48f,-.125f+direccion*.12f));
            Flecha(flechas[1],new(.48f,-.125f),new(.48f,-.125f-direccion*.12f));
            Flecha(flechas[2],new(-direccion*.11f,.227f),new(direccion*.15f,.227f));
        }
        else
        {
            Flecha(flechas[0],new(-.44f,-.105f),new(-.47f,-.105f+direccion*.12f));
            Flecha(flechas[1],new(.44f,-.105f),new(.47f,-.105f+direccion*.12f));
            Flecha(flechas[2],new(.12f,.09f),new(.15f,.09f+direccion*.13f));
        }
        foreach(var flecha in flechas) flecha.startColor=flecha.endColor=new Color(1,1,1,.46f+.54f*esfuerzo);
    }

    void Flecha(LineRenderer linea,Vector2 a,Vector2 b)
    {
        Vector2 direccion=(b-a).normalized;
        Vector2 lateral=new(-direccion.y,direccion.x), basePunta=b-direccion*.040f;
        trazo[0]=P(a); trazo[1]=P(b); trazo[2]=P(basePunta+lateral*.023f);
        trazo[3]=P(b); trazo[4]=P(basePunta-lateral*.023f);
        linea.positionCount=trazo.Length;
        linea.SetPositions(trazo);

        static Vector3 P(Vector2 p)=>new(p.x,p.y,-.034f);
    }
}
