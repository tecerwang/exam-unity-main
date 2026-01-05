using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UI;

/*
录屏路径：`Assets/Q2/CandyCrush.MP4`

请仔细观察根目录中提供的知名消除游戏 Candy Crush 录屏中，选关界面对话框 Play 按钮的动画效果，请复刻这一效果，使用代码实现或者 Animation 均可，动画包括：
1. 按钮出现
2. 按钮按下
3. 按钮弹起
*/

public class Q2 : MonoBehaviour
{
    [SerializeField]
    private Button button = null; 

    public void OnShowBtnClick()
    {
        IEnumerator ShowBtnAnim()
        {
            idleAnimValue.strength = 0;
            scaleEaseBackAnimValue.strength = 1;
            button.GetComponent<Image>().color = Color.white;
            touchDownAnimValue.value = Vector2.one;

            float startTime = Time.time;
            float duration = 0.5f;
            // 模拟回弹3次
            AnimationCurve curveX = new AnimationCurve(
                new Keyframe(0, 0),
                new Keyframe(0.6f, 1.2f),
                new Keyframe(0.7f, 0.9f),
                new Keyframe(0.8f, 1.1f),
                new Keyframe(0.9f, 1.05f),
                new Keyframe(0.95f, 0.95f),
                new Keyframe(1f, 1f));

            // 模拟回弹3次
            AnimationCurve curveY = new AnimationCurve(
                new Keyframe(0, 0),
                new Keyframe(0.4f, 1.2f),
                new Keyframe(0.5f, 0.9f),
                new Keyframe(0.6f, 1.1f),
                new Keyframe(0.7f, 1.05f),
                new Keyframe(0.8f, 0.95f),
                new Keyframe(0.9f, 1f),
                new Keyframe(1f, 1f));

            // 模拟z轴旋转
            AnimationCurve curveR = new AnimationCurve(
                new Keyframe(0, 0),
                new Keyframe(0.25f, -10f),
                new Keyframe(0.5f, 0f),
                new Keyframe(0.6f, -3f),
                  new Keyframe(0.7f, 0f),
                new Keyframe(1f, 0f));

            while (Time.time - startTime < duration)
            {
                float t = (Time.time - startTime) / duration;
                idleAnimValue.strength = 1 - t;
                scaleEaseBackAnimValue.value = Vector2.one * scaleEaseBackAnimValue.strength;
                scaleEaseBackAnimValue.value = new Vector2(curveX.Evaluate(t), curveY.Evaluate(t));
                button.transform.eulerAngles = new Vector3(0, 0, curveR.Evaluate((Time.time - startTime) / duration));
                yield return null;
            }
            scaleEaseBackAnimValue.value = Vector2.one;
            idleAnimValue.strength = 1;
        }

        StartCoroutine(ShowBtnAnim());
    }

    [SerializeField]
    private AnimationCurve touchDownCurve;
    public void OnTouchDownBtnClick()
    {
        button.GetComponent<Image>().color = Color.gray;

        IEnumerator TouchDownBtnAnim()
        {
            idleAnimValue.strength = 0;

            float startTime = Time.time;
            float duration = 0.35f;
            touchDownAnimValue.value = Vector2.one;
            
            while (Time.time - startTime < duration)
            {
                float t = (Time.time - startTime) / duration;
                idleAnimValue.strength = 1 - t;
                touchDownAnimValue.value = Vector2.one * touchDownAnimValue.strength;
                touchDownAnimValue.value = new Vector2(touchDownCurve.Evaluate(1 - t), touchDownCurve.Evaluate(1 - t));
                yield return null;
            }
            idleAnimValue.strength = 1;
        }
        StartCoroutine(TouchDownBtnAnim());
    }
    
    [SerializeField]
    private AnimationCurve touchUpCurve;
    public void OnTouchUpBtnClick()
    {
        button.GetComponent<Image>().color = Color.white;

        IEnumerator TouchUpBtnAnim()
        {
            idleAnimValue.strength = 0;

            float startTime = Time.time;
            float duration = 0.35f;
            while (Time.time - startTime < duration)
            {
                float t = (Time.time - startTime) / duration;
                idleAnimValue.strength = 1 - t;
                touchDownAnimValue.value = Vector2.one * touchDownAnimValue.strength;
                touchDownAnimValue.value = new Vector2(touchUpCurve.Evaluate(t), touchUpCurve.Evaluate(t));
                yield return null;
            }
            idleAnimValue.strength = 1;
        }
        StartCoroutine(TouchUpBtnAnim());
    }    

    private void Awake()
    {
        StartCoroutine(PlayIdleAnim());
    }

    private AnimationValue idleAnimValue = new AnimationValue();
    private AnimationValue scaleEaseBackAnimValue = new AnimationValue();
    private AnimationValue touchDownAnimValue = new AnimationValue();

    private void Update()
    {
        /// 融合不同放缩动画
        button.transform.localScale = idleAnimValue.value * scaleEaseBackAnimValue.value * touchDownAnimValue.value;
    }

    /// <summary>
    /// 待机动画是 x y 轴依次放缩，有 PI/2 度相位差的循环动画
    /// </summary>
    public IEnumerator PlayIdleAnim()
    {
        float time = 0.0f;
        float idleAnimSpeed = 6f;
        while (true)
        {
            time += Time.deltaTime;
            float scaleX = 1.0f + 0.02f * Mathf.Sin(time * idleAnimSpeed) * idleAnimValue.strength;
            float scaleY = 1.0f + 0.02f * Mathf.Sin(time * idleAnimSpeed - Mathf.PI / 2.0f) * idleAnimValue.strength;
            idleAnimValue.value = new Vector2(scaleX, scaleY);
            yield return null;
        }
    }

    public class AnimationValue
    {
        /// <summary>
        /// 强度
        /// </summary>
        public float strength = 1f;
        /// <summary>
        /// 放缩
        /// </summary>
        public Vector2 value = Vector2.one;
    }
}
