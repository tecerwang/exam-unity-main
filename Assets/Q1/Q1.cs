using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

/**
界面上有三个输入框，分别对应 X,Y,Z 的值，请实现 {@link Q1.onGenerateBtnClick} 函数，生成一个 10 × 10 的可控随机矩阵，并显示到界面上，矩阵要求如下：
1. {@link COLORS} 中预定义了 5 种颜色
2. 每个点可选 5 种颜色中的 1 种
3. 按照从左到右，从上到下的顺序，依次为每个点生成颜色，(0, 0)为左上⻆点，(9, 9)为右下⻆点，(0, 9)为右上⻆点
4. 点(0, 0)随机在 5 种颜色中选取
5. 其他各点的颜色计算规则如下，设目标点坐标为(m, n）：
    a. (m, n - 1)所属颜色的概率为基准概率加 X%
    b. (m - 1, n)所属颜色的概率为基准概率加 Y%
    c. 如果(m, n - 1)和(m - 1, n)同色，则该颜色的概率为基准概率加 Z%
    d. 其他颜色平分剩下的概率
*/

public class Q1 : MonoBehaviour
{
    private static readonly Color[] COLORS = new Color[]
    {
        Color.red,
        Color.green,
        Color.blue,
        Color.yellow,
        new Color(1f, 0.5f, 0f) // Orange
    };

    // 每个格子的大小
    private const float GRID_ITEM_SIZE = 75f;

    [SerializeField]
    private InputField xInputField = null;

    [SerializeField]
    private InputField yInputField = null;

    [SerializeField]
    private InputField zInputField = null;

    [SerializeField]
    private Transform gridRootNode = null;

    [SerializeField]
    private GameObject gridItemPrefab = null;

    public const int rowCount = 10;
    public const int colCount = 10;
    public const int maxColorIndex = 4;

    private Container container = new Container();
    private GameObject[] gameObjs = new GameObject[rowCount * colCount];

    public void OnGenerateBtnClick()
    {
        container.GenerateAllItems();
        if (float.TryParse(xInputField.text, out var valueX))
        {
            container.probabilityX = Mathf.Clamp01(valueX);
        }
        if (float.TryParse(xInputField.text, out var valueY))
        {
            container.probabilityX = Mathf.Clamp01(valueY);
        }
        if (float.TryParse(xInputField.text, out var valueZ))
        {
            container.probabilityX = Mathf.Clamp01(valueZ);
        }

        var gridSize = gridRootNode.GetComponent<RectTransform>().sizeDelta;
        var width = gridSize.x / colCount;
        var height = gridSize.y / rowCount;
        var offset = new Vector2(width / 2 - gridSize.x / 2, height / 2 - gridSize.y / 2);

        for (int i = 0; i < gameObjs.Length; i++)
        {
            if (gameObjs[i] == null)
            {
                gameObjs[i] = GameObject.Instantiate(gridItemPrefab, gridRootNode);
                var rectTransform = gameObjs[i].GetComponent<RectTransform>();
                rectTransform.anchoredPosition = new Vector2((i % colCount) * width, i / colCount * height) + offset;
            }
            gameObjs[i].GetComponent<Graphic>().color = COLORS[container.items[i]];
        }
    }


    private class Container
    { 
        public int[] items = new int[rowCount * colCount];

        public float probabilityX = 0.5f;
        public float probabilityY = 0.5f;
        public float probabilityZ = 0.5f;

        public int GetItemColorIndex(int x, int y)
        {
            return y * colCount + x;
        }

        public int GetColor(int x, int y)
        {
            return items[GetItemColorIndex(x, y)];
        }

        private void GenerateOneItem(int x, int y)
        { 
            float value = Random.Range(0, 1);
            // 生成一个格子的颜色分为 4 种情况：
            // 1.(0,0)格子，随机生成颜色
            // 2.(m,0)，参考 m-1 列方格子颜色，增加 y 概率； (0,n) 参考 n-1 行 增加 x 概率
            // 3.(m, n - 1)和(m - 1, n)不同色， 1 - x -y 后平分剩余概率, 再计算 两种相邻颜色概率
            // 4.(m, n - 1)和(m - 1, n)同色，， 1 - z 后平分剩余概率，再计算改颜色 增加 z 的概率
            int colorIndex = 0;
            int colorCount = (maxColorIndex + 1);
            float split = 1;
            var pArray = new float[colorCount];
            // 情况 1
            if (x == 0 && y == 0)
            {
                split = 1f / colorCount;
            }
            // 情况 2
            else if (x == 0 && y > 0)
            { 
                split = (1f - probabilityX) / colorCount;
                var color_0_M1 = items[GetItemColorIndex(x, y - 1)];
                pArray[color_0_M1] = probabilityX;
            }
            // 情况 2
            else if (x > 0 && y == 0)
            {
                split = (1 - probabilityY) / colorCount;
                var color_M1_0 = items[GetItemColorIndex(x - 1, y)];
                pArray[color_M1_0] = probabilityY;
            }
            else
            {
                // 情况 3， 4
                var color_0_M1 = items[GetItemColorIndex(x, y - 1)];
                var color_M1_0 = items[GetItemColorIndex(x - 1, y)];
                if (color_0_M1 == color_M1_0)
                {
                    split = (1 - probabilityZ) / colorCount;
                    pArray[color_0_M1] = probabilityZ;
                }
                else
                {
                    split = (1 - probabilityX - probabilityY) / colorCount;
                    pArray[color_0_M1] = probabilityX;
                    pArray[color_M1_0] = probabilityY;
                }
            }

            for (int i = 0; i < colorCount; i++)
            {
                pArray[i] += split;
            }

            // 检查概率是否为1
            Assert.AreEqual((decimal)(pArray.Sum()), 1, "sum of probabilities must be equal with 1f");
            colorIndex = GetNextRandomValueFallingIndex(pArray);

            items[GetItemColorIndex(x, y)] = colorIndex;
        }

        /// <summary>
        /// 概率落入到那个 index 上
        /// </summary>
        /// <param name="probabilities"></param>
        /// <returns></returns>
        private int GetNextRandomValueFallingIndex(float[] probabilities)
        {
            var rand = Random.Range(0, 1f);
            for (int i = 0; i < probabilities.Length - 1; i++)
            {
                // 将当前的概率总和累加到后一个
                probabilities[i + 1] = probabilities[i] + probabilities[i + 1];
                if (rand >= probabilities[i] && rand < probabilities[i + 1])
                {
                    return i;
                }
            }
            return probabilities.Length - 1;
        }

        public void GenerateAllItems()
        {
            for (int y = 0; y < rowCount; y++)
            {
                for (int x = 0; x < colCount; x++)
                {
                    GenerateOneItem(x, y);
                }
            }
        }
    }
}
