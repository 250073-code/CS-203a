using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;

namespace Game.Scripts.LiveObjects
{
    public class Crate1 : MonoBehaviour
    {
        [SerializeField] private float _punchDelay;
        [SerializeField] private float _holdForceMultiplier = 2f;
        [SerializeField] private GameObject _wholeCrate, _brokenCrate;
        [SerializeField] private Rigidbody[] _pieces;
        [SerializeField] private BoxCollider _crateCollider;
        [SerializeField] private InteractableZone _interactableZone;
        private bool _isReadyToBreak = false;
        private PlayerInputAction _crateInput;

        private List<Rigidbody> _brakeOff = new List<Rigidbody>();

        private void Awake()
        {
            _crateInput = new PlayerInputAction();
        }

        private void OnEnable()
        {
            InteractableZone.onZoneInteractionComplete += InteractableZone_onZoneInteractionComplete;
            _crateInput.Crate.Enable();
        }

        private void InteractableZone_onZoneInteractionComplete(InteractableZone zone)
        {
            if (_isReadyToBreak == false && _brakeOff.Count > 0)
            {
                _wholeCrate.SetActive(false);
                _brokenCrate.SetActive(true);
                _isReadyToBreak = true;
            }

            if (_isReadyToBreak && zone.GetZoneID() == 6) //Crate zone            
            {
                _crateInput.Crate.Distruction.performed += ctx =>
                {
                    if (ctx.interaction is HoldInteraction)
                    {
                            if (_brakeOff.Count > 0)
                            {
                                BreakPart(_holdForceMultiplier);
                                StartCoroutine(PunchDelay());
                            }
                            else if (_brakeOff.Count == 0)
                            {
                                _isReadyToBreak = false;
                                _crateCollider.enabled = false;
                                _interactableZone.CompleteTask(6);
                                Debug.Log("Completely Busted");
                            }
                    }
                    else
                    {
                        if (_brakeOff.Count > 0)
                        {
                            BreakPart();
                            StartCoroutine(PunchDelay());
                        }
                        else if (_brakeOff.Count == 0)
                        {
                            _isReadyToBreak = false;
                            _crateCollider.enabled = false;
                            _interactableZone.CompleteTask(6);
                            Debug.Log("Completely Busted");
                        }
                    }
                };
            }

            /*if (_isReadyToBreak == false && _brakeOff.Count >0)
            {
                _wholeCrate.SetActive(false);
                _brokenCrate.SetActive(true);
                _isReadyToBreak = true;
            }

            if (_isReadyToBreak && zone.GetZoneID() == 6) //Crate zone            
            {
                if (_brakeOff.Count > 0)
                {
                    BreakPart();
                    StartCoroutine(PunchDelay());
                }
                else if(_brakeOff.Count == 0)
                {
                    _isReadyToBreak = false;
                    _crateCollider.enabled = false;
                    _interactableZone.CompleteTask(6);
                    Debug.Log("Completely Busted");
                }
            }*/
        }

        private void Start()
        {
            _brakeOff.AddRange(_pieces);
            
        }

        public void BreakPart(float forceMultiplier = 1f)
        {
            int rng = Random.Range(0, _brakeOff.Count);
            _brakeOff[rng].constraints = RigidbodyConstraints.None;
            Vector3 baseForce = new Vector3(1f, 1f, 1f);
            _brakeOff[rng].AddForce(baseForce * forceMultiplier, ForceMode.Impulse); //changed from Force to Impulse
            _brakeOff.Remove(_brakeOff[rng]);            
        }

        IEnumerator PunchDelay()
        {
            float delayTimer = 0;
            while (delayTimer < _punchDelay)
            {
                yield return new WaitForEndOfFrame();
                delayTimer += Time.deltaTime;
            }

            _interactableZone.ResetAction(6);
        }

        private void OnDisable()
        {
            InteractableZone.onZoneInteractionComplete -= InteractableZone_onZoneInteractionComplete;
            _crateInput.Crate.Disable();
        }
    }
}
