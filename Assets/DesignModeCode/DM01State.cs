using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DM01State : MonoBehaviour
{
    void Start()
    {
        Context context = new Context();
        context.SetState(new ConcreteStateA(context));

        context.Request(5);   // A处理，5<=10，还是A
        context.Request(15);  // A处理，15>10，切换到B
        context.Request(25);  // B处理，25>20，切换到C
        context.Request(35);  // C处理，35>30，切换到A
        context.Request(1);   // A处理，1<=10，还是A
    }
}

public class Context
{
    State m_State = null;

    public void Request(int Value)
    {
        m_State.Handle(Value);
    }

    public void SetState(State theState)
    {
        Debug.Log("Context.SetState :" + theState);
        m_State = theState;
    }
}

public abstract class State
{
    protected Context m_Context = null;
    public State(Context theContext)
    {
        m_Context = theContext;
    }
    public abstract void Handle(int Value);
}

// 状态A
public class ConcreteStateA : State
{
    public ConcreteStateA(Context theContext) : base(theContext) {}

    public override void Handle (int Value)
    {
        Debug.Log("ConcreteStateA.Handle");
        if (Value > 10)
            m_Context.SetState(new ConcreteStateB(m_Context));
    }
}

// 状态B
public class ConcreteStateB : State
{
    public ConcreteStateB(Context theContext) : base(theContext) {}

    public override void Handle (int Value)
    {
        Debug.Log("ConcreteStateB.Handle");
        if (Value > 20)
            m_Context.SetState(new ConcreteStateC(m_Context));
    }
}

// 状态C
public class ConcreteStateC : State
{
    public ConcreteStateC(Context theContext) : base(theContext) {}

    public override void Handle (int Value)
    {
        Debug.Log("ConcreteStateC.Handle");
    if (Value > 30)
        m_Context.SetState(new ConcreteStateA(m_Context));
    }
}
