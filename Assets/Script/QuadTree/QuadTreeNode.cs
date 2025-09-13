using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuadTreeNode
{
    public static int maxDepth;
    public Vector2 center;//位置
    public Vector2 size;//尺寸，此处设定每个节点的管辖区域都为正方形，因此只需设定边长
    public List<QuadTreeNode> childNodes;// 该节点维护的列表
    public List<AbstractMeshGenerator> meshObjects;
    public bool isDivided=> childNodes != null;
    private int depth;  // 当前深度

    public QuadTreeNode(Vector2 center, Vector2 size,int depth)
    {
        this.center = center;
        this.size = size;
        this.depth = depth;
    }

    public bool insert(AbstractMeshGenerator meshObject)//插入物体对象，注意判断是否是已有的物体对象
    {
        Vector2 min = new Vector2(meshObject.bounds.min.x, meshObject.bounds.min.y),
                max = new Vector2(meshObject.bounds.max.x, meshObject.bounds.max.y);
        if (!Overlaps(min,max)) return false;//如果不相交，不插入，返回错误

        //如果相交，但是当前节点已经是最大深度，或者插入对象与边界线重叠，则插入到当前对象的
        if (depth==maxDepth||CrossSplitLine(min,max))
        {
            if(!meshObjects.Contains(meshObject))
                meshObjects.Add(meshObject);
        }
        else//如果相交，深度不是最大，且并未压十字线，则递归子节点插入
        {
            if(!isDivided)//未创建子节点则要先创建
                SubDivide();

            foreach(QuadTreeNode node in childNodes)
            {
                node.insert(meshObject); //递归子节点查询插入
            }

        }

        return true;
    }

    public void SubDivide()
    {
        childNodes=new List<QuadTreeNode>(4);
        childNodes[0] = new QuadTreeNode(center + new Vector2(-1, 1) * size, size / 2, depth + 1);
        childNodes[1] = new QuadTreeNode(center + new Vector2(1, 1) * size, size / 2, depth + 1);
        childNodes[2] = new QuadTreeNode(center + new Vector2(-1, -1) * size, size / 2, depth + 1);
        childNodes[3] = new QuadTreeNode(center + new Vector2(1, -1) * size, size / 2, depth + 1);
    }

    List<AbstractMeshGenerator> QueryArea(Vector2 min,Vector2 max)
    {
        if(!Overlaps(min,max)) return null;//如果区域没有重叠，返回空

        List<AbstractMeshGenerator> result = new List<AbstractMeshGenerator>();

        foreach(AbstractMeshGenerator meshObject in meshObjects)//先遍历当前节点的所有物体
        {
            Vector2 objMin = new Vector2(meshObject.bounds.min.x, meshObject.bounds.min.y),
                 objMax = new Vector2(meshObject.bounds.max.x, meshObject.bounds.max.y);

            //判断物体是否与区域相交
            if (min.x <= objMax.x && max.x >= objMin.x &&
          min.y <= objMax.y && max.y >= objMin.y)
            {
                result.Add(meshObject);
            }
        }
        //递归查询子节点
        foreach(QuadTreeNode node in childNodes)
        {

            result.AddRange(node.QueryArea(min,max));
        }

        return result;
    }



    // 判断参数min和max围成的矩形区域是否和当前区域有重叠
    public bool Overlaps(Vector2 min, Vector2 max)
    {

        var (boundMin, boundMax) = (this.center - Vector2.one * this.size / 2, this.center + Vector2.one * this.size / 2);

        if (min.x <= boundMax.x && max.x >= boundMin.x &&
               min.y <= boundMax.y && max.y >= boundMin.y)
            return true;

        return false;
    }

    // 判断参数min和max围成的矩形区域是否和划分子区域的十字分割线中的任意一根有交叉
    public bool CrossSplitLine(Vector2 min, Vector2 max)
    {
        // AABB的x和y的任意一个轴上，如果跨过了0点，则代表压线
        if ((min.x < center.x && max.x > center.x) || (min.y < center.y && max.y > center.y))
            return true;

        return false;
    }

}
