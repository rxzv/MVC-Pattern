using System.Collections.Generic;
using AbilitySystem.Model;
using AbilitySystem.View;
using UnityEngine.EventSystems;
using Utilities;

namespace AbilitySystem.Controller
{
    public class AbilityController
    {
        readonly AbilityModel model;
        readonly AbilityView view;
        readonly Queue<AbilityCommand> abilityQueue = new();
        readonly CountdownTimer timer = new CountdownTimer(0);

        public AbilityController(AbilityModel model, AbilityView view)
        {
            this.model = model;
            this.view = view;

            ConnectModel();
            ConnectView();
        }

        public void Update(float deltaTime)
        {
            timer.Tick(deltaTime);  
            view.UpdateRadial(timer.Progress);

            if (!timer.IsRunning && abilityQueue.TryDequeue(out AbilityCommand command))
            {
                command.Execute();
                timer.Reset(command.duration);
                timer.Start();
            }
        }

        void ConnectView()
        {
            for (int i = 0; i < view.buttons.Length; i++)
            {
                view.buttons[i].RegisterListener(OnAbilityButtonPressed);
            }
            view.UpdateButtonSprites(model.abilities);
        }

        void OnAbilityButtonPressed(int index)
        {
            if (timer.Progress < 0.25f || !timer.IsRunning)
            {
                if(model.abilities[index] != null)
                    abilityQueue.Enqueue(model.abilities[index].CreateCommand());
            }
            EventSystem.current.SetSelectedGameObject(null);
        }
        
        void ConnectModel()
        {
            model.abilities.AnyValueChanged += UpdateButtons;
        }
        
        void UpdateButtons(IList<Ability> updatedAbilities) => view.UpdateButtonSprites(updatedAbilities);
        
        public class Builder
        {
            readonly AbilityModel model = new AbilityModel();

            public Builder WithAbilities(AbilityData[] datas)
            {
                foreach (var data in datas)
                {
                    model.Add(new Ability(data));
                }
                return this;
            }

            public AbilityController Build(AbilityView view)
            {
                Preconditions.CheckNotNull(view);
                return new AbilityController(model, view);
            }
        }
    }
}